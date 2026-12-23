using System.Buffers.Binary;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;

namespace NootFit;

/// <summary>The size and palettes of an 8bpp TIM.</summary>
public sealed record TextureLimits(int Width, int Height, int Palettes)
{
    // A texture page is 128 pixels across, and the PC game's models have a palette for each.
    public const int PageWidth = 128;

    public static TextureLimits Of(byte[] tim, string path)
    {
        if (tim.Length < 20 || BinaryPrimitives.ReadInt32LittleEndian(tim) != 16 ||
            BinaryPrimitives.ReadInt32LittleEndian(tim.AsSpan(4)) != 9 ||
            BinaryPrimitives.ReadUInt16LittleEndian(tim.AsSpan(16)) != 256)
        {
            throw new FitException($"{path} is not an 8 bits per pixel TIM with 256 colours per palette.");
        }
        var file = new TimFile(tim);
        return new TextureLimits(file.Width, file.Height, BinaryPrimitives.ReadUInt16LittleEndian(tim.AsSpan(18)));
    }
}

public static class Texture
{
    // Palettes are stored in video memory from row 480, and a CLUT ID holds the row from bit 6.
    private const int FirstClut = 480 << 6;

    /// <summary>Cuts the Pingu TIM down to the target's size, if everything the mesh uses still fits.</summary>
    public static byte[] Convert(byte[] pingu, string path, TextureLimits limits, Md1 mesh)
    {
        var source = TextureLimits.Of(pingu, path);
        var width = Math.Min(source.Width, limits.Width);
        var height = Math.Min(source.Height, limits.Height);
        var palettes = Math.Min(source.Palettes, limits.Palettes);

        void Check(int page, int clut, params int[] rows)
        {
            var neededWidth = ((page & 0x0F) + 1) * TextureLimits.PageWidth;
            var neededPalettes = ((clut - FirstClut) >> 6) + 1;
            if (neededWidth > width || rows.Max() >= height)
                throw new FitException($"The Pingu texture does not fit in the target's {limits.Width} x {limits.Height} TIM.");
            if (neededPalettes < 1 || neededPalettes > palettes)
                throw new FitException($"The Pingu texture needs {neededPalettes} palettes, but the target's TIM has {limits.Palettes}.");
        }
        foreach (var part in mesh.ToBuilder().Parts)
        {
            foreach (var t in part.TriangleTextures)
                Check(t.page, t.clutId, t.v0, t.v1, t.v2);
            foreach (var t in part.QuadTextures)
                Check(t.page, t.clutId, t.v0, t.v1, t.v2, t.v3);
        }

        // Written here as TimFile cannot remove palettes or set where they go in video memory,
        // and its ResizeImage stores the wrong length for 8 bits per pixel.
        var image = 8 + BinaryPrimitives.ReadInt32LittleEndian(pingu.AsSpan(8));
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(pingu.AsSpan(0, 8));
        writer.Write(12 + palettes * 512);
        writer.Write(pingu.AsSpan(12, 6));
        writer.Write((ushort)palettes);
        writer.Write(pingu.AsSpan(20, palettes * 512));
        writer.Write(12 + width * height);
        writer.Write(pingu.AsSpan(image + 4, 4));
        writer.Write((ushort)(width / 2));
        writer.Write((ushort)height);
        for (var y = 0; y < height; y++)
            writer.Write(pingu.AsSpan(image + 12 + y * source.Width, width));
        return stream.ToArray();
    }
}
