using System.Buffers.Binary;
using IntelOrca.Biohazard.Model;

namespace NootFit;

/// <summary>The room a TIM has, as 8 bits per pixel, and its number of palettes.</summary>
public sealed record TextureLimits(int Width, int Height, int Palettes)
{
    // A texture page is 128 pixels across, and the PC game's models have a palette for each.
    public const int PageWidth = 128;

    public static TextureLimits Of(byte[] tim, string path)
    {
        var image = new TimImage(tim, path);
        // A 4 bits per pixel TIM fills the same video memory as an 8 bits per pixel one of half its width.
        return new TextureLimits(image.Width * image.BitsPerPixel / 8, image.Height, image.Palettes);
    }
}

public static class Texture
{
    // Palettes are stored in video memory from row 480, and a CLUT ID holds the row from bit 6.
    private const int FirstClut = 480 << 6;

    /// <summary>The texture page that a mesh's page ID selects, counted from the left of the TIM.</summary>
    public static int PageOf(int pageId) => pageId & 0x0F;

    /// <summary>The row of palettes that a CLUT ID selects.</summary>
    public static int PaletteOf(int clutId) => (clutId - FirstClut) >> 6;

    /// <summary>
    /// Makes an 8 bits per pixel TIM with the target's size and palettes. The Pingu mesh only uses
    /// page 0 and palette 0, but the game may draw parts of a creature with others that its own
    /// texture has. So every page is a copy of page 0, and every palette a copy of palette 0.
    /// </summary>
    public static byte[] Convert(byte[] pingu, string path, TextureLimits limits, Md1 mesh)
    {
        var source = new TimImage(pingu, path);
        if (source.BitsPerPixel != 8)
            throw new FitException($"{path} is not an 8 bits per pixel TIM.");
        var height = Math.Min(source.Height, limits.Height);
        if (Math.Min(source.Width, limits.Width) < TextureLimits.PageWidth)
            throw new FitException($"The Pingu texture does not fit in the target's {limits.Width} x {limits.Height} TIM.");
        if (source.Palettes < 1 || limits.Palettes < 1)
            throw new FitException("The Pingu texture needs a palette, but a TIM has none.");

        foreach (var part in TextureAudit.Read(mesh, source))
        {
            if (part.Pages is not [0] || part.Palettes is not [0] || part.MaxU >= TextureLimits.PageWidth)
                throw new FitException($"Part {part.Part} uses more than the first page and palette of the Pingu texture.");
            if (part.MaxV >= height)
                throw new FitException($"The Pingu texture does not fit in the target's {limits.Width} x {limits.Height} TIM.");
        }

        // Written here as TimFile cannot remove palettes or set where they go in video memory,
        // and its ResizeImage stores the wrong length for 8 bits per pixel.
        var image = 8 + BinaryPrimitives.ReadInt32LittleEndian(pingu.AsSpan(8));
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(pingu.AsSpan(0, 8));
        writer.Write(12 + limits.Palettes * 512);
        writer.Write(pingu.AsSpan(12, 4));
        writer.Write((ushort)256);
        writer.Write((ushort)limits.Palettes);
        for (var i = 0; i < limits.Palettes; i++)
            writer.Write(pingu.AsSpan(20, 512));
        writer.Write(12 + limits.Width * height);
        writer.Write(pingu.AsSpan(image + 4, 4));
        writer.Write((ushort)(limits.Width / 2));
        writer.Write((ushort)height);
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < limits.Width; x++)
                writer.Write((byte)source.IndexAt(x % TextureLimits.PageWidth, y));
        }
        return stream.ToArray();
    }
}
