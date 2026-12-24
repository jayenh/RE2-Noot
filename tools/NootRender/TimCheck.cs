using System.Buffers.Binary;
using NootFit;

namespace NootRender;

public enum TimSeverity
{
    Error,
    Warning
}

public sealed record TimFinding(string Check, string Message, TimSeverity Severity);

/// <summary>Checks that a 4 or 8 bits per pixel TIM with a CLUT agrees with itself.</summary>
public static class TimCheck
{
    // Each block starts with its length, a position in video memory, a width and a height.
    private const int BlockHeader = 12;

    /// <summary>Returns everything found, which is nothing for a good TIM.</summary>
    /// <param name="reference">A TIM that this one should match in size, depth and palettes.</param>
    public static IReadOnlyList<TimFinding> Run(byte[] tim, byte[]? reference = null)
    {
        var findings = new List<TimFinding>();
        void Error(string check, string message) => findings.Add(new(check, message, TimSeverity.Error));
        uint U32(long offset) => BinaryPrimitives.ReadUInt32LittleEndian(tim.AsSpan((int)offset));
        int U16(long offset) => BinaryPrimitives.ReadUInt16LittleEndian(tim.AsSpan((int)offset));
        bool Holds(long offset, int count) => offset + count <= tim.Length;

        if (!Holds(0, 8))
        {
            Error("file-size", $"The file is {tim.Length} bytes, too short for the TIM header.");
            return findings;
        }

        if (U32(0) != 16)
            Error("magic", $"The magic is 0x{U32(0):X8}, not 0x00000010.");

        var flags = U32(4);
        var bits = (flags & 7) switch { 0 => 4, 1 => 8, _ => 0 };
        var hasClut = (flags & 8) != 0;
        if ((flags & ~15u) != 0 || bits == 0)
            Error("flags", $"The flags 0x{flags:X8} are not those of a 4 or 8 bits per pixel TIM.");
        if (!hasClut)
            Error("flags", $"The flags 0x{flags:X8} say there is no CLUT.");

        // Blocks are found by their stored lengths, as a reader of the file would find them.
        long offset = 8;
        int? palettes = null;
        if (hasClut)
        {
            if (!Holds(offset, BlockHeader))
            {
                Error("file-size", $"The file ends at {tim.Length} bytes, inside the CLUT block header.");
                return findings;
            }

            var length = U32(offset);
            var colours = U16(offset + 8);
            var height = U16(offset + 10);
            var expected = BlockHeader + (long)colours * height * 2;
            if (length != expected)
                Error("clut-length", $"The CLUT block says {length} bytes, but {colours} x {height} colours need {expected}.");

            if (bits != 0 && colours != 1 << bits)
                Error("colour-count", $"The CLUT has {colours} colours a palette, but {bits} bits per pixel needs {1 << bits}.");

            // The number of palettes that the block has room for.
            var held = colours == 0 ? 0 : (length - (double)BlockHeader) / (colours * 2);
            if (height == 0 || held != height)
                Error("palette-count", $"The CLUT height is {height}, but the block holds {held:0.##} palettes.");
            palettes = height;

            if (length < BlockHeader)
                return findings;
            offset += length;
        }

        if (!Holds(offset, BlockHeader))
        {
            Error("file-size", $"The file is {tim.Length} bytes, but the pixel block header ends at {offset + BlockHeader}.");
            return findings;
        }

        // The pixel block stores its width in 16-bit words, whatever the depth.
        var pixelLength = U32(offset);
        var words = U16(offset + 8);
        var rows = U16(offset + 10);
        var needed = BlockHeader + (long)words * rows * 2;
        if (pixelLength != needed)
            Error("pixel-length", $"The pixel block says {pixelLength} bytes, but its stated size needs {needed}.");

        var total = offset + pixelLength;
        if (tim.Length != total)
            Error("file-size", $"The file is {tim.Length} bytes, but its blocks add up to {total}.");

        if (reference != null && bits != 0)
            Compare(findings, words * 16 / bits, rows, bits, palettes ?? 0, reference);
        return findings;
    }

    private static void Compare(List<TimFinding> findings, int width, int height, int bits, int palettes, byte[] reference)
    {
        void Warn(string check, string message) => findings.Add(new(check, message, TimSeverity.Warning));

        TimImage other;
        try
        {
            other = new TimImage(reference, "The reference");
        }
        catch (FitException e)
        {
            Warn("reference", e.Message);
            return;
        }

        void Same(string check, string name, int actual, int expected)
        {
            if (actual != expected)
                Warn(check, $"The {name} is {actual}, but the reference's is {expected}.");
        }

        Same("reference-width", "width", width, other.Width);
        Same("reference-height", "height", height, other.Height);
        Same("reference-depth", "bit depth", bits, other.BitsPerPixel);
        Same("reference-palettes", "palette count", palettes, other.Palettes);
    }
}
