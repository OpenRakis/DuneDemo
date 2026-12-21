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
using DuneRepro.Engine.Resources;

internal static class Program
{
    private static int Main(string[] args)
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
        return fail == 0 ? 0 : 1;
    }
}