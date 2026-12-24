// Minimal PNG writer for the vshot verification mode (step 2C video
// presentation gate): packed BGRA32 pixels -> 8-bit RGB PNG, no dependencies.
//
// PNG structure: 8-byte signature, then length-prefixed chunks (IHDR/IDAT/
// IEND), each chunk CRC32-protected over type+data. The IDAT stream is a zlib
// wrapper (0x78 0x9C header + raw DEFLATE scanlines + Adler-32 trailer);
// every scanline is prefixed with filter byte 0 (None).
using System;
using System.IO;

internal static class PngDump
{
    public static void WriteRgb24(string path, byte[] bgra, int width, int height, int stride)
    {
        // Convert BGRA32 -> packed RGB24 scanlines with filter byte 0.
        var raw = new byte[height * (1 + width * 3)];
        int r = 0;
        for (int y = 0; y < height; y++)
        {
            raw[r++] = 0; // filter: None
            for (int x = 0; x < width; x++)
            {
                int o = y * stride + x * 4;
                raw[r++] = bgra[o + 2]; // R
                raw[r++] = bgra[o + 1]; // G
                raw[r++] = bgra[o + 0]; // B
            }
        }

        using var fs = File.Create(path);
        fs.Write(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
        WriteChunk(fs, "IHDR", IHdr(width, height));
        WriteChunk(fs, "IDAT", Zlib(raw));
        WriteChunk(fs, "IEND", Array.Empty<byte>());
    }

    private static byte[] IHdr(int width, int height)
    {
        var d = new byte[13];
        BE(d, 0, (uint)width);
        BE(d, 4, (uint)height);
        d[8] = 8;  // bit depth
        d[9] = 2;  // color type: RGB
        return d;  // compression/filter/interlace all 0
    }

    private static void WriteChunk(Stream s, string type, byte[] data)
    {
        var len = new byte[4];
        BE(len, 0, (uint)data.Length);
        s.Write(len);
        var typeBytes = System.Text.Encoding.ASCII.GetBytes(type);
        s.Write(typeBytes);
        s.Write(data);
        var crc = new byte[4];
        uint c = Crc32(typeBytes, data);
        crc[0] = (byte)(c >> 24); crc[1] = (byte)(c >> 16);
        crc[2] = (byte)(c >> 8); crc[3] = (byte)c;
        s.Write(crc);
    }

    private static void BE(byte[] d, int offset, uint value)
    {
        d[offset + 0] = (byte)(value >> 24);
        d[offset + 1] = (byte)(value >> 16);
        d[offset + 2] = (byte)(value >> 8);
        d[offset + 3] = (byte)value;
    }

    private static byte[] Zlib(byte[] raw)
    {
        using var ms = new MemoryStream(raw.Length + 64);
        ms.WriteByte(0x78); // CMF: deflate, 32K window
        ms.WriteByte(0x9C); // FLG: default compression (check: (0x78*256+0x9C)%31==0)
        using (var deflated = new System.IO.Compression.DeflateStream(ms, System.IO.Compression.CompressionLevel.Optimal, leaveOpen: true))
        {
            deflated.Write(raw, 0, raw.Length);
        }
        uint adler = Adler32(raw);
        ms.WriteByte((byte)(adler >> 24));
        ms.WriteByte((byte)(adler >> 16));
        ms.WriteByte((byte)(adler >> 8));
        ms.WriteByte((byte)adler);
        return ms.ToArray();
    }

    private static uint Adler32(byte[] data)
    {
        uint a = 1, b = 0;
        foreach (byte x in data)
        {
            a = (a + x) % 65521;
            b = (b + a) % 65521;
        }
        return (b << 16) | a;
    }

    private static readonly uint[] CrcTable = BuildCrcTable();

    private static uint[] BuildCrcTable()
    {
        var t = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++)
                c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            t[n] = c;
        }
        return t;
    }

    private static uint Crc32(byte[] a, byte[] b)
    {
        uint c = 0xFFFFFFFF;
        foreach (byte x in a) c = CrcTable[(c ^ x) & 0xFF] ^ (c >> 8);
        foreach (byte x in b) c = CrcTable[(c ^ x) & 0xFF] ^ (c >> 8);
        return c ^ 0xFFFFFFFF;
    }
}