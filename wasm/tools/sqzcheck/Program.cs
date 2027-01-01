// Verification harness: decode every dunedemo\*.SQZ with the managed
// SqzDecoder (the faithful port of the 017E:BBCE decoder body) and write the
// unpacked bytes to cs_out\<NAME>.bin so compare_sqz.py can diff them against
// the independent Python emulator (wasm\tools\sqz_probe.py).
//
// Usage: dotnet run --project wasm\tools\sqzcheck -c Release -- [demoDir]
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using DuneRepro.Engine.Audio;
using DuneRepro.Engine.Music;
using DuneRepro.Engine.Resources;
using DuneRepro.Engine.Runtime;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        string repoRoot = @"C:\Users\noalm\source\repos\DuneDemo";
        string demo = args.Length > 0 ? args[0] : Path.Combine(repoRoot, "dunedemo");
        string outDir = Path.Combine(AppContext.BaseDirectory, "cs_out");
        Directory.CreateDirectory(outDir);

        // Trace mode: SQZTRACE_NAME=<NAME> dumps the per-block C# trace so it
        // can be diffed against the Python emulator's trace_py_<NAME>.txt.
        string traceName = Environment.GetEnvironmentVariable("SQZTRACE_NAME");
        if (!string.IsNullOrEmpty(traceName))
        {
            string path = Path.Combine(demo, traceName + ".SQZ");
            byte[] packed = File.ReadAllBytes(path);
            var lines = new List<string>();
            SqzDecoder.Trace = s => lines.Add(s);
            byte[] dec = SqzDecoder.Decode(packed);
            string traceOut = Path.Combine(AppContext.BaseDirectory, $"trace_cs_{traceName}.txt");
            File.WriteAllLines(traceOut, lines);
            Console.WriteLine($"{traceName}: {lines.Count} trace lines -> {traceOut}");
            Console.WriteLine($"  dec.Length={dec.Length} word0={packed[0] | (packed[1] << 8)}");
            return 0;
        }

        // Clean previous outputs so a stale file can't mask a failure.
        foreach (var stale in Directory.GetFiles(outDir, "*.bin"))
            File.Delete(stale);

        var files = Directory.GetFiles(demo, "*.SQZ");
        Array.Sort(files, StringComparer.OrdinalIgnoreCase);

        int ok = 0, fail = 0;
        foreach (var path in files)
        {
            string name = Path.GetFileNameWithoutExtension(path);
            byte[] packed = File.ReadAllBytes(path);
            try
            {
                byte[] dec = SqzDecoder.Decode(packed);
                File.WriteAllBytes(Path.Combine(outDir, name + ".bin"), dec);

                int word0 = packed[0] | (packed[1] << 8);
                int word1 = packed[3] | (packed[4] << 8);
                int hdrSum = 0;
                for (int i = 0; i < 6; i++) hdrSum += packed[i];
                hdrSum &= 0xFF;

                string status = (word1 == packed.Length && hdrSum == 0xAB && dec.Length == word0)
                    ? "OK " : "BAD";
                if (status == "OK ") ok++; else fail++;

                string hex = Convert.ToHexString(SHA256.HashData(dec));
                Console.WriteLine($"{status} {name,-10} comp={packed.Length,6} dec={dec.Length,6} " +
                                  $"w1={word1,6} sum={hdrSum:X02} sha256={hex.Substring(0, 16).ToLowerInvariant()}");
            }
            catch (Exception e)
            {
                fail++;
                Console.WriteLine($"ERR {name,-10} {e.GetType().Name}: {e.Message}");
            }
        }

        Console.WriteLine($"\n{ok} ok, {fail} fail  (wrote {outDir})");
        int loaderFailures = await VerifyLoaderAssets();
        int musicFailures = VerifyMusicOplWiring();
        return fail == 0 && loaderFailures == 0 && musicFailures == 0 ? 0 : 1;
    }

    private static int VerifyMusicOplWiring()
    {
        byte[] player = AssetStore.Decoded["DUNEADL"];
        byte[] module = AssetStore.Decoded["WORMINTR"];
        int tableBase = module[0] | (module[1] << 8);
        if (player.Length != 2065 || module.Length != 25956 ||
            tableBase != 0x621C || tableBase + 21 * 40 != module.Length)
        {
            Console.WriteLine($"MUSIC ASSET DIFF: player={player.Length}, module={module.Length}, instrumentTable=0x{tableBase:X4}");
            return 1;
        }

        using var sink = new OplSinkAdapter(realBackend: false);
        var writes = new List<(int Port, int Value)>();
        var music = MusicStack.FromLoadedAssets((port, value) =>
        {
            writes.Add((port, value));
            sink.PortWrite(port, value);
        });
        music.StartMusic();

        (int Port, int Value)[] expected =
        {
            (0x388, 0x01), (0x389, 0x20),
            (0x388, 0xBD), (0x389, 0x00),
            (0x388, 0x08), (0x389, 0x40),
        };
        if (writes.Count < expected.Length || (writes.Count & 1) != 0)
        {
            Console.WriteLine($"MUSIC OPL WRITE COUNT DIFF: got={writes.Count}, expected at least {expected.Length} even writes");
            return 1;
        }

        for (int i = 0; i < writes.Count; i += 2)
        {
            if (writes[i].Port != 0x388 || writes[i + 1].Port != 0x389)
            {
                Console.WriteLine($"MUSIC OPL PAIR ORDER DIFF at {i / 2}: got ports=0x{writes[i].Port:X3}/0x{writes[i + 1].Port:X3}");
                return 1;
            }
        }

        for (int i = 0; i < expected.Length; i++)
        {
            if (writes[i] != expected[i])
            {
                Console.WriteLine($"MUSIC OPL WRITE DIFF at {i}: got=0x{writes[i].Port:X3}/0x{writes[i].Value:X2}, " +
                                  $"expected=0x{expected[i].Port:X3}/0x{expected[i].Value:X2}");
                return 1;
            }
        }

        if (sink.Chip.RegisterCache[0x01] != 0x20 ||
            sink.Chip.RegisterCache[0xBD] != 0x00 ||
            sink.Chip.RegisterCache[0x08] != 0x40)
        {
            Console.WriteLine("MUSIC OPL CHIP DIFF: startup register values did not reach Opl3Fm");
            return 1;
        }

        Console.WriteLine($"music OPL: DUNEADL={player.Length} bytes, WORMINTR={module.Length} bytes, " +
                          $"{writes.Count / 2} ordered register pairs reached Opl3Fm");
        return 0;
    }

    private static async Task<int> VerifyLoaderAssets()
    {
        await AssetStore.LoadAsync().ConfigureAwait(false);
        AssetStore.OpenRawRequests.Clear();

        const ushort EngineSegment = 0x0D48;
        const ushort CallerSegment = 0x2000;
        const ushort CallerOffset = 0x1000;
        const ushort TableOffset = 0x63DE;
        const ushort InitialHeapTop = 0x4074;

        var scene = new SceneSystem();
        scene.Heap.FileOpener = AssetStore.OpenRaw;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int checkedFiles = 0;
        int checkedSqz = 0;
        int checkedRaw = 0;
        int failures = 0;

        if (scene.Ds.BaseSegment != EngineSegment)
        {
            Console.WriteLine($"LOADER DS DIFF: got={scene.Ds.BaseSegment:X4}, expected={EngineSegment:X4}");
            failures++;
        }

        for (int id = 0; id < 92; id++)
        {
            ushort record = scene.Ds.W((0x42A7 + id * 2) & 0xFFFF);
            if (record is 0 or 0xFFFF)
                continue;
            string name = ReadName(scene.Ds, (record + 2) & 0xFFFF);
            if (!AssetStore.Raw.TryGetValue(name, out byte[] packed) || !seen.Add(name))
                continue;

            ushort recordSize = scene.Ds.W(record);
            ushort callerOffset = name.Equals("TABLAT.BIN", StringComparison.OrdinalIgnoreCase)
                ? TableOffset
                : CallerOffset;
            ushort callerSegment = name.Equals("TABLAT.BIN", StringComparison.OrdinalIgnoreCase)
                ? EngineSegment
                : CallerSegment;
            scene.Di = callerOffset;
            scene.EsSeg = callerSegment;
            scene.Ds.W(0x54AC, 0);
            scene.Ds.W(0x54AE, InitialHeapTop);
            scene.Ds.W(0x54B0, 0x9FFF);
            scene.Ds.W(0x54B6, 0);

            long opensBefore = scene.Heap.Int21OpenSuccesses;
            long bbceOkBefore = scene.Heap.BbceOk;
            long bbceErrBefore = scene.Heap.BbceErr;
            scene.Heap.LoadResourceEntry((ushort)id);

            bool compressed = name.EndsWith(".SQZ", StringComparison.OrdinalIgnoreCase);
            byte[] expected = compressed
                ? AssetStore.Decoded[Path.GetFileNameWithoutExtension(name)]
                : packed;
            ushort expectedDi = recordSize == 0 ? callerOffset : (ushort)0;
            ushort expectedEs = recordSize == 0 ? callerSegment : InitialHeapTop;
            (ushort actualDi, ushort actualEs) = scene.Heap.LastPayload;
            if (actualDi != expectedDi || actualEs != expectedEs)
            {
                Console.WriteLine($"LOADER DIFF {id:X2} {name}: payload={actualEs:X4}:{actualDi:X4}, expected={expectedEs:X4}:{expectedDi:X4}");
                failures++;
            }

            int linear = ((int)actualEs << 4) + actualDi;
            int mismatch = -1;
            for (int i = 0; i < expected.Length; i++)
            {
                if (scene.Heap.Mem.Rd(linear + i) != expected[i])
                {
                    mismatch = i;
                    break;
                }
            }
            if (mismatch >= 0)
            {
                Console.WriteLine($"LOADER DATA DIFF {id:X2} {name} at 0x{mismatch:X}: got={scene.Heap.Mem.Rd(linear + mismatch):X2}, expected={expected[mismatch]:X2}");
                failures++;
            }
            if (actualEs == scene.Ds.BaseSegment)
            {
                for (int i = 0; i < expected.Length; i++)
                {
                    if (scene.Ds.B((actualDi + i) & 0xFFFF) != expected[i])
                    {
                        Console.WriteLine($"LOADER DS VIEW DIFF {id:X2} {name} at 0x{i:X}");
                        failures++;
                        break;
                    }
                }
            }

            ushort expectedTop = recordSize == 0
                ? InitialHeapTop
                : (ushort)(InitialHeapTop + ((expected.Length + 15) >> 4));
            if (scene.Ds.W(0x54AE) != expectedTop)
            {
                Console.WriteLine($"LOADER TOP DIFF {id:X2} {name}: got={scene.Ds.W(0x54AE):X4}, expected={expectedTop:X4}");
                failures++;
            }

            if (scene.Heap.Int21OpenSuccesses != opensBefore + 1 ||
                (compressed && scene.Heap.BbceOk != bbceOkBefore + 1) ||
                (!compressed && scene.Heap.BbceErr != bbceErrBefore + 1))
            {
                Console.WriteLine($"LOADER STATE DIFF {id:X2} {name}: opens={scene.Heap.Int21OpenSuccesses - opensBefore}, bbce={scene.Heap.BbceOk - bbceOkBefore}/{scene.Heap.BbceErr - bbceErrBefore}");
                failures++;
            }

            checkedFiles++;
            if (compressed)
                checkedSqz++;
            else
                checkedRaw++;
        }

        if (checkedFiles != AssetStore.Raw.Count)
        {
            Console.WriteLine($"LOADER INVENTORY DIFF: checked={checkedFiles}, assets={AssetStore.Raw.Count}");
            failures++;
        }

        foreach (var (name, count) in AssetStore.OpenRawRequests)
        {
            if (count <= 0)
            {
                Console.WriteLine($"LOADER OPEN MISS {name}");
                failures++;
            }
        }

        Console.WriteLine($"loader: {checkedFiles} assets ({checkedSqz} SQZ, {checkedRaw} raw), {failures} fail");
        return failures;
    }

    private static string ReadName(DsPage ds, int offset)
    {
        var name = new System.Text.StringBuilder();
        for (int i = 0; i < 256; i++)
        {
            byte value = ds.B((offset + i) & 0xFFFF);
            if (value == 0)
                return name.ToString();
            name.Append((char)value);
        }

        throw new InvalidDataException($"resource name at DS:{offset:X4} is not terminated");
    }
}