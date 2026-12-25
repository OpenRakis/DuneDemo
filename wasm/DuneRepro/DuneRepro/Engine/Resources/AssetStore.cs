// Demo data assets: the 32 .SQZ containers plus the raw .DAT/.HIF/.SAL/.BIN
// files the original DUNEDEM.EXE reads from disk. In the browser they are
// static web assets under assets/ fetched over HTTP; on a desktop run they are
// read from the repo's dunedemo\ folder. The demo's own loader (RLE resource
// loader/heap, docs\re\017E-part3.md) consumes these after unpacking.
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DuneRepro.Engine.Resources;

public static class AssetStore
{
    // The demo's complete data set (dunedemo\). Names are the original
    // uppercase file names; the server may serve them case-insensitively.
    public static readonly string[] SqzNames =
    {
        "ATTACK", "BACK", "BALCON", "BARO", "CHAN", "CHANKISS", "CRYO",
        "DUNE386", "DUNEADL", "DUNECHAR", "DUNEPCS", "DUNES", "DUNEVGA",
        "FEYD", "INTDS", "JESS", "KYNE", "LETO", "MAP", "MAP2", "ORNY",
        "ORNYTK", "PAUL", "PERS", "SHAI", "SHAI2", "SIET1", "SKY", "STARS",
        "STIL", "SUNRS", "WORMINTR",
    };

    public static readonly string[] RawNames =
    {
        "CONDIT.DAT", "DIALOGUE.DAT", "PHRASES.DAT", "ICONES.HIF",
        "PALACE.SAL", "SIET.SAL", "SIET0.HIF", "TABLAT.BIN", "VER.BIN",
    };

    // The browser runtime requires an absolute BaseAddress even for relative
    // request URIs. main.js passes globalThis.location.href as the first app
    // argument (see wwwroot\main.js), so derive the origin from there.
    static readonly Lazy<HttpClient> Http = new(() => new HttpClient
    {
        BaseAddress = ResolveBaseAddress(),
    });

    static Uri ResolveBaseAddress()
    {
        if (!IsBrowser) return new Uri("file:///");
        foreach (var arg in Environment.GetCommandLineArgs())
            if (Uri.TryCreate(arg, UriKind.Absolute, out var u) &&
                (u.Scheme is "http" or "https"))
                return u;
        return new Uri("http://localhost/");
    }

    static Dictionary<string, byte[]>? _raw;
    static Dictionary<string, byte[]>? _decoded;

    /// <summary>True when running on browser-WASM (fetch-backed assets).</summary>
    public static bool IsBrowser => OperatingSystem.IsBrowser();

    /// <summary>All asset files, raw bytes keyed by original name.</summary>
    public static IReadOnlyDictionary<string, byte[]> Raw =>
        _raw ?? throw new InvalidOperationException("LoadAsync not called");

    /// <summary>.SQZ assets after SqzDecoder.Decode, keyed by base name.</summary>
    public static IReadOnlyDictionary<string, byte[]> Decoded =>
        _decoded ?? throw new InvalidOperationException("LoadAsync not called");

    /// <summary>Resolve a loader file request to the raw packed .SQZ bytes.
    /// The demo's loader reaches DOS through int 21 AH=3D (open) with an ASCIIZ
    /// path at DS:DX; <see cref="Engine.Runtime.HeapManager.FileOpener"/> is the
    /// seam that serves it. The faithful BA15 loader expands the RLE itself
    /// (017E:BBCE), so it needs the <b>compressed</b> input — not
    /// <see cref="Decoded"/>. Returns null when the name does not resolve to a
    /// known .SQZ asset (the loader then observes CF=1, identical to a null
    /// FileOpener). Mapping is by base file name; <see cref="Raw"/> is
    /// case-insensitive, so "attack.sqz", "ATTACK.SQZ" and a bare "ATTACK"
    /// all resolve.</summary>
    /// <summary>Telemetry: every name the loader family asked OpenRaw for,
    /// with a hit/miss count. Keys are as requested (case-insensitive); the
    /// value is the request count, negatives flag misses (count * -1). Used by
    /// the oplsink harness to diff the model's requested-name set against the
    /// oracle exec-BP capture.</summary>
    public static readonly Dictionary<string, int> OpenRawRequests = new(StringComparer.OrdinalIgnoreCase);

    public static byte[]? OpenRaw(string path)
    {
        string name = System.IO.Path.GetFileName(path);
        if (name.Length == 0) { OpenRawRequests["<empty>"] = IncMiss("<empty>"); return null; }
        var raw = _raw;
        if (raw is null) { OpenRawRequests[name] = IncMiss(name); return null; }
        if (raw.TryGetValue(name, out byte[]? data)) { OpenRawRequests[name] = IncHit(name); return data; }
        if (name.IndexOf('.') < 0 && raw.TryGetValue(name + ".SQZ", out data)) { OpenRawRequests[name] = IncHit(name); return data; }
        OpenRawRequests[name] = IncMiss(name);
        return null;
    }

    // Misses are tracked as negative counts so a single dictionary shows both.
    static int IncHit(string name) => OpenRawRequests.TryGetValue(name, out int v) && v < 0 ? v + 1 : 1;
    static int IncMiss(string name) => OpenRawRequests.TryGetValue(name, out int v) && v > 0 ? v - 1 : -1;

    public static async Task LoadAsync(CancellationToken ct = default)
    {
        var raw = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in SqzNames) raw.Add(name + ".SQZ", await LoadOneAsync(name + ".SQZ", ct).ConfigureAwait(false));
        foreach (var name in RawNames) raw.Add(name, await LoadOneAsync(name, ct).ConfigureAwait(false));

        var decoded = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in SqzNames)
            decoded.Add(name, SqzDecoder.Decode(raw[name + ".SQZ"]));

        _raw = raw;
        _decoded = decoded;
    }

    static async Task<byte[]> LoadOneAsync(string fileName, CancellationToken ct)
    {
        if (IsBrowser)
        {
            using var resp = await Http.Value.GetAsync($"assets/{fileName}", ct).ConfigureAwait(false);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadAsByteArrayAsync(ct).ConfigureAwait(false);
        }

        // Desktop fallback: walk up from the binary to the repo root and read
        // dunedemo\ (the read-only reference data set).
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "dunedemo", fileName)))
            dir = dir.Parent;
        if (dir is null)
            throw new FileNotFoundException($"cannot locate dunedemo\\{fileName} from {AppContext.BaseDirectory}");
        return await File.ReadAllBytesAsync(Path.Combine(dir.FullName, "dunedemo", fileName), ct).ConfigureAwait(false);
    }
}