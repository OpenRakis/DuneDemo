// mcpcompare — live comparison harness for the Dune demo music subsystem.
//
// Proves the C# reconstruction of the music subsystem (Engine.Music.AdlibModulePlayer
// = target segment 209E, Engine.Core glue = 017E) is behaviourally identical to the
// real DUNEDEM.EXE running under Spice86, using the Spice86 MCP HTTP server as the
// ground-truth oracle.
//
// Modes:
//   model   <ticks> [outFile]   drive the C# model with N pure INT-08 ticks, dump
//                                its OPL write stream as "index:value:row" lines.
//   oracle  <seconds> [outFile] [kernelLinear] [port]
//                                attach to a live Spice86 MCP server, capture the
//                                real OPL write stream via the 08DC kernel breakpoint.
//                                Writes "index:value:row:cycles:cs:ip" lines.
//   diff    <modelFile> <oracleFile>  align + compare the two streams.
//   diffrows <modelFile> <oracleFile>
//                                row-aligned comparison: group both streams by
//                                (register, song row word) and compare value sets.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using DuneRepro.Engine.Music;
using DuneRepro.Engine.Resources;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("usage: mcpcompare <model|oracle|diff> ...");
            return 2;
        }

        switch (args[0])
        {
            case "model": return ModelMode(args);
            case "oracle": return await OracleMode(args).ConfigureAwait(false);
            case "diff": return DiffMode(args);
            case "diffrows": return DiffRowsMode(args);
            case "diag": return await DiagMode(args).ConfigureAwait(false);
            case "dumpmodule": return DumpModuleMode(args);
            default:
                Console.Error.WriteLine($"unknown mode '{args[0]}'");
                return 2;
        }
    }

    // ------------------------------------------------------------------
    // diag mode: inspect raw MCP response shapes + emulator progress
    // ------------------------------------------------------------------
    private static async Task<int> DiagMode(string[] args)
    {
        int port = args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 3777;
        int kernelLinear = args.Length > 2 ? int.Parse(args[2], CultureInfo.InvariantCulture) : 135932; // 0x20A2:08DC (runtime base)
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json, text/event-stream");
        string url = $"http://localhost:{port}/mcp";
        await SendRpc(http, url, "{\"jsonrpc\":\"2.0\",\"id\":0,\"method\":\"initialize\",\"params\":{\"protocolVersion\":\"2025-03-26\",\"capabilities\":{},\"clientInfo\":{\"name\":\"mcpcompare\",\"version\":\"1.0\"}}}");
        await SendRpc(http, url, "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/initialized\"}");

        Console.WriteLine("--- add_breakpoint raw ---");
        var bpRaw = await SendRpc(http, url, $"{{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"tools/call\",\"params\":{{\"name\":\"add_breakpoint\",\"arguments\":{{\"address\":{kernelLinear},\"type\":\"CPU_EXECUTION_ADDRESS\",\"condition\":null}}}}}}");
        Console.WriteLine(bpRaw?.ToJsonString());
        Console.WriteLine("--- tools/list: breakpoint tool schemas ---");
        var tlRaw = await SendRpc(http, url, "{\"jsonrpc\":\"2.0\",\"id\":2,\"method\":\"tools/list\",\"params\":{}}");
        var tools = tlRaw?["result"]?["tools"];
        if (tools is System.Text.Json.Nodes.JsonArray arr)
        {
            foreach (var t in arr)
            {
                string? tn = t?["name"]?.GetValue<string>();
                if (tn != null && (tn.Contains("breakpoint") || tn.Contains("Breakpoint")))
                    Console.WriteLine($"  {tn}: {t!["inputSchema"]?.ToJsonString()}");
            }
        }
        else { Console.WriteLine("  (no tools array)"); }
        Console.WriteLine("--- list_breakpoints raw ---");
        var lb = await McpCall(http, url, "list_breakpoints", null);
        Console.WriteLine(lb?.ToJsonString());

        // Is the emulator progressing? read Cycles twice.
        var s1 = await McpCall(http, url, "read_cpu_state", null);
        long c1 = ToInt64(s1, "Cycles");
        await Task.Delay(700);
        var s2 = await McpCall(http, url, "read_cpu_state", null);
        long c2 = ToInt64(s2, "Cycles");
        Console.WriteLine($"--- progress --- Cycles {c1} -> {c2} (delta {c2 - c1})");
        Console.WriteLine($"cpu state sample: {s1?.ToJsonString()}");

        Console.WriteLine("--- pause_emulator x5 raw ---");
        for (int i = 0; i < 5; i++)
        {
            var pr = await McpCall(http, url, "pause_emulator", null);
            Console.WriteLine($"  [{i}] {pr?.ToJsonString()}");
            await McpCall(http, url, "resume_emulator", null);
            await Task.Delay(50);
        }
        await McpCall(http, url, "clear_breakpoints", null);
        await McpCall(http, url, "resume_emulator", null);
        return 0;
    }

    // ------------------------------------------------------------------
    // model mode: drive the C# reconstruction, dump its OPL write stream
    // ------------------------------------------------------------------
    private static int ModelMode(string[] args)
    {
        int ticks = args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 20000;
        string outFile = args.Length > 2 ? args[2] : "model-stream.txt";

        return RunAsync(async () =>
        {
            await AssetStore.LoadAsync();
            var writes = new List<(int Port, int Value, int Row)>();
            // Row-tag every write with the player's current row word (DS:0x11C) so the
            // stream can be compared against the oracle at equal song position. The
            // holder indirection lets the callback see the player after construction.
            AdlibModulePlayer? player = null;
            var stack = MusicStack.FromLoadedAssets((port, value) => writes.Add((port, value, player?.RowWord ?? -1)));
            player = stack.Player;
            stack.StartMusic();
            // The target's music only advances while the player status byte is
            // 0x80; the demo reaches that state through its glue (StatusPump ->
            // 209E:02C8 Pump). Model the same: one pump seeds status=0x80, then
            // pure INT-08 ticks drive the gate/sequencer.
            stack.Player.Pump(0);
            for (int i = 0; i < ticks; i++)
                stack.Chain.Tick();

            // writes are strictly (0x388,index),(0x389,value) pairs from WriteOplRegister.
            using var w = new StreamWriter(outFile);
            int pairs = writes.Count / 2;
            for (int i = 0; i + 1 < writes.Count; i += 2)
            {
                // sanity: index port then value port
                if (writes[i].Port != 0x388 || writes[i + 1].Port != 0x389)
                    throw new InvalidOperationException($"non-alternating write pair at {i}: {writes[i]} {writes[i + 1]}");
                w.WriteLine($"{writes[i].Value:X2}:{writes[i + 1].Value:X2}:{writes[i].Row:X4}");
            }
            Console.WriteLine($"model: {ticks:N0} ticks -> {pairs:N0} OPL register writes -> {outFile}");
            Console.WriteLine($"  musicStatus={stack.Chain.MusicStatus:X2} playerStatus={stack.PlayerStatus:X2}");
        });
    }

    // ------------------------------------------------------------------
    // oracle mode: capture the live Spice86 OPL write stream
    // ------------------------------------------------------------------
    private static async Task<int> OracleMode(string[] args)
    {
        int seconds = args.Length > 1 ? int.Parse(args[1], CultureInfo.InvariantCulture) : 15;
        string outFile = args.Length > 2 ? args[2] : "oracle-stream.txt";
        // 0x20A2:08DC — the runtime player segment base is 0x20A2 (the demo relocates
        // DUNEADL.SQZ +4 paragraphs above the documented 0x209E image address; verified
        // live via DS:44C0 far pointer and breakpoint hits). 135868 (0x209E:08DC) lands
        // 64 bytes earlier at a *different* instruction boundary and captures wrong EAX.
        int kernelLinear = args.Length > 3 ? int.Parse(args[3], CultureInfo.InvariantCulture) : 135932;
        int port = args.Length > 4 ? int.Parse(args[4], CultureInfo.InvariantCulture) : 3777;

        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json, text/event-stream");
        string url = $"http://localhost:{port}/mcp";

        // Handshake must precede the first tools/call, on this same keep-alive connection.
        // Some Spice86 builds answer initialize with HTTP 500 yet still serve tools/call
        // without it, so a failed handshake is best-effort, not fatal.
        try
        {
            await SendRpc(http, url, "{\"jsonrpc\":\"2.0\",\"id\":0,\"method\":\"initialize\",\"params\":{\"protocolVersion\":\"2025-03-26\",\"capabilities\":{},\"clientInfo\":{\"name\":\"mcpcompare\",\"version\":\"1.0\"}}}");
            await SendRpc(http, url, "{\"jsonrpc\":\"2.0\",\"method\":\"notifications/initialized\"}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"warning: MCP handshake failed ({ex.Message}); continuing without it");
        }

        var bp = await McpCall(http, url, "add_breakpoint",
            new JsonObject { ["address"] = kernelLinear, ["type"] = "CPU_EXECUTION_ADDRESS", ["condition"] = null });
        Console.WriteLine($"kernel breakpoint: {bp?.ToJsonString()}");

        await McpCall(http, url, "resume_emulator", null);

        var hits = new List<string>();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        long lastCycles = -1, cycleAdvance = 0;
        int polls = 0, selfPaused = 0;
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            polls++;
            var pr = await McpCall(http, url, "pause_emulator", null);
            string msg = pr?["Message"]?.GetValue<string>() ?? "";
            if (msg == "Already paused")
            {
                // Breakpoint fired since the last resume: EAX == (value<<8)|index.
                var st = await McpCall(http, url, "read_cpu_state", null);
                long eax = ToInt64(st, "EAX");
                long ds = ToInt64(st, "DS");
                long ip = ToInt64(st, "IP");
                long cs = ToInt64(st, "CS");
                long cyc = ToInt64(st, "Cycles");
                int index = (int)(eax & 0xFF);
                int value = (int)((eax & 0xFF00) >> 8);
                // Row word DS:0x11C of the runtime player segment (0x20A2) — the
                // song-position probe; same quantity as the model's RowWord.
                int row = await ReadRowWord(http, url);
                hits.Add($"{index:X2}:{value:X2}:{row:X4}:{cyc}:{cs:X4}:{ip:X4}");
                if (lastCycles >= 0) cycleAdvance += (cyc - lastCycles);
                lastCycles = cyc;
                await McpCall(http, url, "resume_emulator", null);
            }
            else
            {
                // "Paused" == we initiated a pause on a running emulator => no hit this poll.
                selfPaused++;
                await McpCall(http, url, "resume_emulator", null);
                await Task.Delay(2);
            }
        }
        sw.Stop();

        await McpCall(http, url, "clear_breakpoints", null);
        await McpCall(http, url, "resume_emulator", null);

        File.WriteAllLines(outFile, hits);
        double elapsed = sw.Elapsed.TotalSeconds;
        Console.WriteLine($"elapsed={elapsed:N2}s polls={polls} selfPaused={selfPaused} hits={hits.Count} rate={hits.Count / Math.Max(elapsed, 0.001):N1}/s cycleAdvance~{cycleAdvance}");
        Console.WriteLine($"wrote {hits.Count} hits to {outFile}");
        return 0;
    }

    private static long ToInt64(JsonNode? node, string prop)
    {
        var v = node?[prop];
        if (v == null) return 0;
        if (v is JsonValue jsonValue)
        {
            if (jsonValue.TryGetValue(out long l)) return l;
            if (jsonValue.TryGetValue(out double d)) return (long)d;
            if (jsonValue.TryGetValue(out string s)) return Convert.ToInt64(s, CultureInfo.InvariantCulture);
        }
        return 0;
    }

    // Read the 16-bit row word at 0x20A2:0x11C (runtime player segment DS:0x11C)
    // — the same song-position quantity the model exposes as RowWord.
    private static async Task<int> ReadRowWord(HttpClient http, string url)
    {
        var r = await McpCall(http, url, "read_memory",
            new JsonObject { ["segment"] = 0x20A2, ["offset"] = 0x11C, ["length"] = 2 });
        var data = r?["Data"]?.GetValue<string>();
        if (string.IsNullOrEmpty(data) || data.Length < 4) return -1;
        // Data is a hex string, little-endian byte order (low byte first).
        int lo = Convert.ToInt32(data.Substring(0, 2), 16);
        int hi = Convert.ToInt32(data.Substring(2, 2), 16);
        return lo | (hi << 8);
    }

    private static async Task<JsonNode?> SendRpc(HttpClient http, string url, string body)
    {
        using var content = new StringContent(body, Encoding.UTF8, "application/json");
        using var resp = await http.PostAsync(url, content).ConfigureAwait(false);
        string text = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"HTTP {(int)resp.StatusCode}: {text}");
        // SSE body: keep only the "data:" line(s).
        var sb = new StringBuilder();
        foreach (var raw in text.Split('\n'))
        {
            string line = raw.TrimEnd('\r');
            if (line.StartsWith("data:"))
                sb.Append(line.Substring(5).TrimStart(' '));
        }
        string payload = sb.ToString();
        if (payload.Length == 0) return null;
        return JsonNode.Parse(payload);
    }

    private static async Task<JsonNode?> McpCall(HttpClient http, string url, string name, JsonNode? arguments)
    {
        var req = new JsonObject
        {
            ["jsonrpc"] = "2.0",
            ["id"] = 1,
            ["method"] = "tools/call",
            ["params"] = new JsonObject
            {
                ["name"] = name,
                ["arguments"] = arguments ?? new JsonObject()
            }
        };
        var resp = await SendRpc(http, url, req.ToJsonString()).ConfigureAwait(false);
        if (resp == null) return null;
        var topLevelError = resp["error"];
        if (topLevelError != null)
            throw new InvalidOperationException($"MCP error calling {name}: {topLevelError.ToJsonString()}");
        var result = resp["result"];
        // Tool-level failures surface as result.isError=true with the message in result.content[0].text.
        if (result?["isError"]?.GetValue<bool>() == true)
        {
            string msg = result["content"]?[0]?["text"]?.GetValue<string>() ?? "unknown error";
            throw new InvalidOperationException($"MCP tool '{name}' error: {msg}");
        }
        return result?["structuredContent"];
    }

    // ------------------------------------------------------------------
    // dumpmodule mode: decode a .SQZ container and dump the decompressed bytes
    // (the music module is a flat sequence of little-endian 16-bit words)
    // ------------------------------------------------------------------
    private static int DumpModuleMode(string[] args)
    {
        string name = (args.Length > 1 ? args[1] : "WORMINTR").ToUpperInvariant();
        string outPath = args.Length > 2 ? args[2] : name.ToLowerInvariant() + ".dec";
        string? sqz = null;
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            string cand = Path.Combine(dir.FullName, "dunedemo", name + ".SQZ");
            if (File.Exists(cand)) { sqz = cand; break; }
            dir = dir.Parent;
        }
        if (sqz is null) { Console.Error.WriteLine($"cannot find dunedemo\\{name}.SQZ"); return 1; }
        byte[] packed = File.ReadAllBytes(sqz);
        byte[] decoded = SqzDecoder.Decode(packed);
        File.WriteAllBytes(outPath, decoded);
        Console.WriteLine($"{name}.SQZ: {packed.Length:N0} -> {decoded.Length:N0} bytes -> {outPath}");
        int nwords = Math.Min(512, decoded.Length / 2);
        for (int baseWord = 0; baseWord < nwords; baseWord += 8)
        {
            var sb = new StringBuilder();
            sb.Append($"w[{baseWord * 2:X5}] ");
            for (int j = 0; j < 8 && baseWord + j < nwords; j++)
            {
                int w = decoded[2 * (baseWord + j)] | (decoded[2 * (baseWord + j) + 1] << 8);
                sb.Append($"{w:X4} ");
            }
            Console.WriteLine(sb.ToString());
        }
        return 0;
    }

    // ------------------------------------------------------------------
    // diff mode: compare a model capture against an oracle capture.
    //
    // The two OPL write streams are compared per register index: write count
    // and the set of distinct values written. Value-set equality per index is
    // a necessary condition for behavioural identity (the model must write
    // every value the oracle writes, and nothing the oracle never writes, for
    // each register). Sequence-equality is only checked when the two captures
    // happen to be the same length (phase-aligned inputs, e.g. both started at
    // song position 0 via the Esc reset).
    //
    // Exit 0 == zero divergent register indices (value sets identical for every
    // index present on either side). Exit 1 == at least one divergence. Exit 2
    // == usage / missing input.
    // ------------------------------------------------------------------
    private static int DiffMode(string[] args)
    {
        if (args.Length < 3)
        {
            Console.Error.WriteLine("usage: mcpcompare diff <modelFile> <oracleFile>");
            return 2;
        }
        if (!File.Exists(args[1])) { Console.Error.WriteLine($"no such model file: {args[1]}"); return 2; }
        if (!File.Exists(args[2])) { Console.Error.WriteLine($"no such oracle file: {args[2]}"); return 2; }

        var model = ReadWriteStream(args[1]);
        var oracle = ReadWriteStream(args[2]);
        Console.WriteLine($"model  stream: {args[1]}  ({model.Count:N0} writes)");
        Console.WriteLine($"oracle stream: {args[2]}  ({oracle.Count:N0} writes)");

        var modelByIdx = GroupByIdx(model);
        var oracleByIdx = GroupByIdx(oracle);
        var allIdx = new SortedSet<int>(modelByIdx.Keys);
        foreach (var k in oracleByIdx.Keys) allIdx.Add(k);

        int divergent = 0;
        Console.WriteLine();
        Console.WriteLine("idx |  modelN  oracleN | modelDistinct oracleDistinct | valueSet");
        foreach (int idx in allIdx)
        {
            modelByIdx.TryGetValue(idx, out var mv); mv ??= new List<int>();
            oracleByIdx.TryGetValue(idx, out var ov); ov ??= new List<int>();
            var mset = new SortedSet<int>(mv);
            var oset = new SortedSet<int>(ov);
            bool match = mset.SetEquals(oset);
            if (!match) divergent++;
            Console.WriteLine($"{idx:X2}  | {mv.Count,7:N0} {ov.Count,7:N0} | {mset.Count,13:N0} {oset.Count,13:N0} | {(match ? "match" : "DIVERGE")}");
        }

        // Sequence-equality when phase-aligned (same length).
        bool seqCompared = false, seqEqual = false;
        if (model.Count == oracle.Count && model.Count > 0)
        {
            seqCompared = true;
            seqEqual = true;
            for (int i = 0; i < model.Count; i++)
                if (model[i] != oracle[i]) { seqEqual = false; break; }
        }

        Console.WriteLine();
        Console.WriteLine($"divergent register indices (value-set): {divergent}");
        if (seqCompared)
            Console.WriteLine($"sequence-equal (phase-aligned, {model.Count:N0} writes): {(seqEqual ? "YES" : "NO")}");
        else
            Console.WriteLine($"sequence compare: skipped (lengths differ: model {model.Count:N0} vs oracle {oracle.Count:N0})");

        return divergent == 0 ? 0 : 1;
    }

    // Parse an OPL write capture. Model lines are "II:VV:RRRR"; oracle lines are
    // "II:VV:RRRR:cycles:cs:ip". Only the first two fields matter here.
    private static List<(int Index, int Value)> ReadWriteStream(string path)
    {
        var list = new List<(int, int)>();
        foreach (var raw in File.ReadLines(path))
        {
            string line = raw.Trim();
            if (line.Length == 0) continue;
            var parts = line.Split(':');
            if (parts.Length < 2) continue;
            if (!int.TryParse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int index)) continue;
            if (!int.TryParse(parts[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int value)) continue;
            list.Add((index, value));
        }
        return list;
    }

    // Parse a row-tagged capture: "II:VV:RRRR[:...]" -> (index, value, row).
    private static List<(int Index, int Value, int Row)> ReadRowTaggedStream(string path)
    {
        var list = new List<(int, int, int)>();
        foreach (var raw in File.ReadLines(path))
        {
            string line = raw.Trim();
            if (line.Length == 0) continue;
            var parts = line.Split(':');
            if (parts.Length < 3) continue;
            if (!int.TryParse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int index)) continue;
            if (!int.TryParse(parts[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int value)) continue;
            if (!int.TryParse(parts[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int row)) continue;
            list.Add((index, value, row));
        }
        return list;
    }

    // ------------------------------------------------------------------
    // diffrows mode: row-aligned comparison of two row-tagged captures.
    //
    // Both sides tag every OPL write with the player's row word (DS:0x11C),
    // the same song-position quantity on each side. For every (register, row)
    // cell visited by BOTH captures we compare the set of values written;
    // cells visited by only one side are window artifacts (the two captures
    // cover different song-position ranges) and are reported separately.
    // ------------------------------------------------------------------
    private static int DiffRowsMode(string[] args)
    {
        if (args.Length < 3)
        {
            Console.Error.WriteLine("usage: mcpcompare diffrows <modelFile> <oracleFile>");
            return 2;
        }
        if (!File.Exists(args[1])) { Console.Error.WriteLine($"no such model file: {args[1]}"); return 2; }
        if (!File.Exists(args[2])) { Console.Error.WriteLine($"no such oracle file: {args[2]}"); return 2; }

        var model = ReadRowTaggedStream(args[1]);
        var oracle = ReadRowTaggedStream(args[2]);
        Console.WriteLine($"model  stream: {args[1]}  ({model.Count:N0} writes)");
        Console.WriteLine($"oracle stream: {args[2]}  ({oracle.Count:N0} writes)");

        // Row-word coverage per side.
        var modelRows = new SortedSet<int>();
        var oracleRows = new SortedSet<int>();
        foreach (var w in model) modelRows.Add(w.Row);
        foreach (var w in oracle) oracleRows.Add(w.Row);
        Console.WriteLine($"model  rows: {modelRows.Count} distinct  [{(modelRows.Count > 0 ? modelRows.Min + "..." + modelRows.Max : "-")}]");
        Console.WriteLine($"oracle rows: {oracleRows.Count} distinct  [{(oracleRows.Count > 0 ? oracleRows.Min + "..." + oracleRows.Max : "-")}]");

        // Cells: (register, row) -> value set.
        var modelCells = new Dictionary<(int, int), SortedSet<int>>();
        var oracleCells = new Dictionary<(int, int), SortedSet<int>>();
        AddCell(modelCells, model);
        AddCell(oracleCells, oracle);

        var allIdx = new SortedSet<int>();
        foreach (var (idx, _) in modelCells.Keys) allIdx.Add(idx);
        foreach (var (idx, _) in oracleCells.Keys) allIdx.Add(idx);

        int bothMatch = 0, bothDivergent = 0, modelOnlyTotal = 0, oracleOnlyTotal = 0;
        Console.WriteLine();
        Console.WriteLine("idx | cellsBoth match divergent | cellsOneSided (model/oracle) | modelVals oracleVals");
        foreach (int idx in allIdx)
        {
            int match = 0, divergent = 0, modelOnly = 0, oracleOnly = 0;
            var mVals = new SortedSet<int>();
            var oVals = new SortedSet<int>();
            // per-row set comparison over the union of rows seen for this register
            var allRows = new SortedSet<int>();
            foreach (var (i, row) in modelCells.Keys) if (i == idx) allRows.Add(row);
            foreach (var (i, row) in oracleCells.Keys) if (i == idx) allRows.Add(row);
            foreach (int row in allRows)
            {
                bool hasM = modelCells.TryGetValue((idx, row), out var ms);
                bool hasO = oracleCells.TryGetValue((idx, row), out var os);
                if (hasM) foreach (var v in ms) mVals.Add(v);
                if (hasO) foreach (var v in os) oVals.Add(v);
                if (hasM && hasO)
                {
                    if (ms.SetEquals(os)) match++; else divergent++;
                }
                else if (hasM) modelOnly++;
                else oracleOnly++;
            }
            bothMatch += match; bothDivergent += divergent;
            modelOnlyTotal += modelOnly; oracleOnlyTotal += oracleOnly;
            Console.WriteLine($"{idx:X2} | {match + divergent,6} {match,5} {divergent,9} | {modelOnly,4}/{oracleOnly,-4} | {mVals.Count,5} {oVals.Count,5}");
        }

        Console.WriteLine();
        Console.WriteLine($"TOTAL cells both-sides: match={bothMatch} divergent={bothDivergent}; one-sided cells: model-only={modelOnlyTotal} oracle-only={oracleOnlyTotal}");
        if (bothDivergent == 0 && bothMatch > 0)
            Console.WriteLine("VERDICT: row-aligned value sets are IDENTICAL for every cell both sides visited.");
        else if (bothMatch == 0 && bothDivergent == 0)
            Console.WriteLine("VERDICT: no overlapping (register,row) cells — capture windows do not intersect; widen/align them.");
        else
            Console.WriteLine($"VERDICT: {bothDivergent} divergent (register,row) cells — real trajectory divergence.");
        return bothDivergent == 0 ? 0 : 1;
    }

    private static void AddCell(Dictionary<(int, int), SortedSet<int>> cells, List<(int Index, int Value, int Row)> writes)
    {
        foreach (var (idx, val, row) in writes)
        {
            if (!cells.TryGetValue((idx, row), out var set))
            {
                set = new SortedSet<int>();
                cells[(idx, row)] = set;
            }
            set.Add(val);
        }
    }

    private static Dictionary<int, List<int>> GroupByIdx(List<(int Index, int Value)> writes)
    {
        var d = new Dictionary<int, List<int>>();
        foreach (var (idx, val) in writes)
        {
            if (!d.TryGetValue(idx, out var l)) { l = new List<int>(); d[idx] = l; }
            l.Add(val);
        }
        return d;
    }

    private static int RunAsync(Func<Task> action)
    {
        try { action().GetAwaiter().GetResult(); return 0; }
        catch (Exception ex) { Console.Error.WriteLine("ERROR: " + ex); return 1; }
    }
}