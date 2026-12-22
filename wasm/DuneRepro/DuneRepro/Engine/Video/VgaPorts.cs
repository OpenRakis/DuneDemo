// VGA port bus for the 1CFC blitter: the ports the demo's blitter library
// actually touches.
//
//   0x3C8  MISCC-ish write index (DAC write index register) — the demo writes
//          the first DAC register index (Blitter1Cfc.WriteDacPixels, 1CFC:0AE8
//          emits `out 3C8h, al` before the pixel stream).
//   0x3C9  DAC data — consecutive writes fill R,G,B of Palette[index], then
//          index++ (standard VGA DAC auto-increment).
//   0x3DA  Input Status Register 1 (VGA; 0x3BA on MDA/mono). Bit 3 is the
//          vertical-retrace / display-enable sense the demo polls:
//          WaitVgaStatusBit (1CFC:097E) spins on In8(port)&8, and the port
//          number itself lives in the memory-backed global Word0194 — so the
//          demo may poll 0x3DA or 0x3BA depending on its mode detection.
//
// On real hardware bit 3 of 3DA alternates with the vertical refresh; the
// native port has no hardware, so the frame scheduler drives VerticalRetrace
// and the poll simply observes it. While inactive the byte reads 0, which
// satisfies the demo's "wait until bit equals expected" gates immediately
// when the expected value is 0.
namespace DuneRepro.Engine.Video;

public sealed class VgaPorts
{
    private readonly VgaScreen _screen;
    private byte _dacIndex;   // current DAC write index (from 3C8)
    private int _dacChannel;  // 0..2 → R,G,B of _dacIndex

    /// <summary>Bit-3 value the demo sees when polling the input-status port.
    /// Driven by the frame scheduler (vertical blanking); defaults to 0.</summary>
    public bool VerticalRetrace;

    public VgaPorts(VgaScreen screen)
    {
        _screen = screen;
    }

    public byte In8(ushort port)
    {
        switch (port)
        {
            case 0x3C9:
                return _screen.Palette[_dacIndex * 3 + _dacChannel]; // DAC data readback
            case 0x3DA:
            case 0x3BA:
                return (byte)(VerticalRetrace ? 0x08 : 0x00);        // input status 1 (bit 3)
            default:
                return 0x00; // unimplemented ports read 0, like an open bus
        }
    }

    public void Out8(ushort port, byte value)
    {
        switch (port)
        {
            case 0x3C8:
                _dacIndex = value;   // set DAC write index (masked by hardware to 8 bits)
                _dacChannel = 0;
                break;
            case 0x3C9:
                _screen.Palette[_dacIndex * 3 + _dacChannel] = value;
                if (++_dacChannel == 3)
                {
                    _dacChannel = 0;
                    _dacIndex = (byte)((_dacIndex + 1) & 0xFF);
                }
                break;
            case 0x3DA:
            case 0x3BA:
                break; // input status is read-only; writes ignored
            default:
                break;
        }
    }

    /// <summary>Attach this port bus to a Machine16's port delegates.</summary>
    public DuneRepro.Engine.Virtual8086.Machine16 Attach(DuneRepro.Engine.Virtual8086.Machine16 m)
    {
        m.PortIn = In8;
        m.PortOut = Out8;
        return m;
    }
}