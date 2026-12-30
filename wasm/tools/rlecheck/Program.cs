// Offline check: drive HeapManager.RleExpand (017E:BBCE runtime transcription)
// directly over every dunedemo\*.SQZ and compare against the validated
// SqzDecoder.Decode. Catches register-modeling bugs in the runtime path that
// the SqzDecoder (separate transcription) does not share.
using System;
using System.IO;
using System.Reflection;
using DuneRepro.Engine.Runtime;
using DuneRepro.Engine.Resources;

internal static class Program
{
    private static int Main(string[] args)
    {
        string demo = args.Length > 0 ? args[0]
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "dunedemo"));
        int ok = 0, fail = 0;
        foreach (var path in Directory.GetFiles(demo, "*.SQZ"))
        {
            byte[] input = File.ReadAllBytes(path);
            string name = Path.GetFileName(path);
            Console.Out.Write($"RUN  {name}{new string(' ', 20)}\r"); Console.Out.Flush();
            try
            {
                byte[] expect = SqzDecoder.Decode(input);
                byte[] got = RunRuntimeExpand(input);
                if (got.Length == expect.Length && SameBytes(got, expect))
                {
                    ok++;
                    Console.WriteLine($"OK   {name,-14} len={input.Length,6} out={got.Length,6}");
                }
                else
                {
                    fail++;
                    int first = FirstDiff(got, expect);
                    Console.WriteLine($"FAIL {name,-14} len={input.Length,6} out={got.Length,6} exp={expect.Length,6} firstDiff={first}");
                }
            }
            catch (Exception ex)
            {
                fail++;
                Console.WriteLine($"ERR  {name,-14} {ex.GetType().Name}: {ex.Message}");
            }
        }
        Console.WriteLine($"\n{ok} ok, {fail} fail");
        return fail == 0 ? 0 : 1;
    }

    private static byte[] RunRuntimeExpand(byte[] input)
    {
        var scenes = new SceneSystem();
        var heap = scenes.Heap;
        var t = typeof(HeapManager);
        const BindingFlags F = BindingFlags.Instance | BindingFlags.NonPublic;

        // Entry state matching the BBCE contract: ES = heap segment, DI = 0,
        // CX = file length, packed input at ES:[0..len) with zeros elsewhere
        // (same context as the SqzDecoder flat model; the decoder never reads
        // outside [0,len) — proven by cold_read_probe.py).
        ushort es = Environment.GetEnvironmentVariable("RLE_ES") is string s && s.Length > 0
            ? ushort.Parse(s, System.Globalization.NumberStyles.HexNumber)
            : (ushort)0;
        SetField(t, heap, "_es", es);
        SetField(t, heap, "_ds", es); // caller sets DS=ES before the BBCE call
        SetField(t, heap, "_di", (ushort)0);
        SetField(t, heap, "_cx", (ushort)input.Length);
        var mem = (RealMem)typeof(HeapManager).GetField("_mem", F)!.GetValue(heap)!;
        int esBase = (es << 4);
        for (int i = 0; i < input.Length; i++) mem.Wr(esBase + i, input[i]);

        heap.RleExpand();

        ushort produced = (ushort)typeof(HeapManager).GetField("_cx", F)!.GetValue(heap)!;
        ushort diAfter = (ushort)typeof(HeapManager).GetField("_di", F)!.GetValue(heap)!;
        if (diAfter != 0) throw new Exception($"DI not restored (={diAfter:X4})");
        var outBuf = new byte[produced];
        for (int i = 0; i < produced; i++) outBuf[i] = mem.Rd(esBase + i);
        return outBuf;
    }

    private static void SetField(Type t, object o, string name, object value) =>
        t.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(o, value);

    private static bool SameBytes(byte[] a, byte[] b)
    {
        for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
        return true;
    }

    private static int FirstDiff(byte[] got, byte[] expect)
    {
        int n = Math.Min(got.Length, expect.Length);
        for (int i = 0; i < n; i++) if (got[i] != expect[i]) return i;
        return got.Length == expect.Length ? -1 : n;
    }
}