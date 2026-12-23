using System.Buffers.Binary;

namespace NootFit;

/// <summary>Reads the pixels and palettes of a 4 or 8 bits per pixel TIM.</summary>
public sealed class TimImage
{
    private readonly byte[] _data;
    private readonly int _paletteWidth;
    private readonly int _pixels;
    private readonly int _stride;

    public int BitsPerPixel { get; }
    /// <summary>The size in pixels. A 4 bits per pixel TIM packs two into each byte.</summary>
    public int Width { get; }
    public int Height { get; }
    /// <summary>The number of rows of palettes, which is what a CLUT ID selects.</summary>
    public int Palettes { get; }

    /// <summary>A texture page is 64 16-bit words of video memory across, whatever the depth.</summary>
    public int PageWidth => 1024 / BitsPerPixel;

    public TimImage(byte[] tim, string path)
    {
        ushort U16(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(tim.AsSpan(offset));
        int I32(int offset) => BinaryPrimitives.ReadInt32LittleEndian(tim.AsSpan(offset));

        FitException Unsupported() => new($"{path} is not a 4 or 8 bits per pixel TIM with palettes.");
        if (tim.Length < 20 || I32(0) != 16 || I32(4) is not (8 or 9))
            throw Unsupported();

        BitsPerPixel = I32(4) == 8 ? 4 : 8;
        _paletteWidth = U16(16);
        Palettes = U16(18);
        var image = 8L + I32(8);
        if (_paletteWidth < 1 << BitsPerPixel || image < 20 + _paletteWidth * Palettes * 2L || image + 12 > tim.Length)
            throw Unsupported();

        _data = tim;
        _pixels = (int)image + 12;
        _stride = U16((int)image + 8) * 2;
        Width = _stride * 8 / BitsPerPixel;
        Height = U16((int)image + 10);
        if (_pixels + (long)_stride * Height > tim.Length)
            throw Unsupported();
    }

    /// <summary>The place in the palette of a pixel.</summary>
    public int IndexAt(int x, int y)
    {
        if (BitsPerPixel == 8)
            return _data[_pixels + y * _stride + x];
        var pair = _data[_pixels + y * _stride + x / 2];
        // The left pixel is in the low bits.
        return x % 2 == 0 ? pair & 0x0F : pair >> 4;
    }

    public Rgb ColourAt(int x, int y, int palette)
    {
        var offset = 20 + (palette * _paletteWidth + IndexAt(x, y)) * 2;
        var value = BinaryPrimitives.ReadUInt16LittleEndian(_data.AsSpan(offset));
        static int Expand(int five) => (five << 3) | (five >> 2);
        return new Rgb(Expand(value & 31), Expand((value >> 5) & 31), Expand((value >> 10) & 31));
    }
}

public readonly record struct Rgb(int R, int G, int B)
{
    public override string ToString() => $"#{R:X2}{G:X2}{B:X2}";
}
