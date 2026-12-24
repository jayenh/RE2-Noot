using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootTimCheckTests
{
    /// <summary>A consistent TIM, 16 rows high and 32 16-bit words across.</summary>
    private static byte[] Tim(int bits, int palettes = 1, int words = 32, int rows = 16)
    {
        var colours = 1 << bits;
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(16);
        writer.Write(bits == 4 ? 8 : 9);
        writer.Write(12 + colours * palettes * 2);
        writer.Write(0);
        writer.Write((ushort)colours);
        writer.Write((ushort)palettes);
        writer.Write(new byte[colours * palettes * 2]);
        writer.Write(12 + words * rows * 2);
        writer.Write(0);
        writer.Write((ushort)words);
        writer.Write((ushort)rows);
        writer.Write(new byte[words * rows * 2]);
        return stream.ToArray();
    }

    private static byte[] Patch(byte[] tim, int offset, int value)
    {
        BitConverter.GetBytes((ushort)value).CopyTo(tim, offset);
        return tim;
    }

    // In the 8-bit TIM the CLUT block is at 8 and the pixel block at 8 + 524.
    public static TheoryData<string, byte[], string[]> Cases() => new()
    {
        { "valid 4-bit", Tim(4), [] },
        { "valid 8-bit", Tim(8, 2), [] },
        { "magic", Patch(Tim(8), 0, 17), ["magic"] },
        { "16-bit", Patch(Tim(8), 4, 10), ["flags"] },
        { "CLUT length", Patch(Tim(8), 8, 526), ["clut-length", "palette-count", "pixel-length", "file-size"] },
        { "palette count", Patch(Tim(8), 18, 2), ["clut-length", "palette-count"] },
        { "colour count", Patch(Tim(8), 4, 8), ["colour-count"] },
        { "pixel length", Patch(Tim(8), 532, 1000), ["pixel-length", "file-size"] },
        { "truncated", Tim(8)[..^1], ["file-size"] },
        { "truncated in the CLUT", Tim(8)[..100], ["file-size"] },
        { "truncated in a header", Tim(8)[..12], ["file-size"] },
        { "trailing byte", [.. Tim(8), 0], ["file-size"] },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Reports_every_problem(string name, byte[] tim, string[] checks)
    {
        var findings = TimCheck.Run(tim);

        Assert.True(checks.SequenceEqual(findings.Select(x => x.Check)), $"{name}: {string.Join(' ', findings)}");
        Assert.All(findings, x => Assert.Equal(TimSeverity.Error, x.Severity));
    }

    [Fact]
    public void Reference_mismatches_are_warnings()
    {
        var findings = TimCheck.Run(Tim(8), Tim(4, 2, 8, 8));

        Assert.Equal(
            ["reference-width", "reference-height", "reference-depth", "reference-palettes"],
            findings.Select(x => x.Check));
        Assert.All(findings, x => Assert.Equal(TimSeverity.Warning, x.Severity));
        Assert.Empty(TimCheck.Run(Tim(8), Tim(8)));
    }

    [Fact]
    public void Christmas_boss_tim_passes()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        var tim = File.ReadAllBytes(Path.Combine(
            root.FullName, "Christmas Files", "DATAPACKS", "XmasEdition", "data", "re2", "emd",
            "[XMAS] Giga Santa", "em02a.TIM"));

        Assert.Empty(TimCheck.Run(tim, tim));
    }
}
