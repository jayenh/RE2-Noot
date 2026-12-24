using System.Buffers.Binary;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootEmdStructureTests
{
    private const int Morph = 0, Edd0 = 1, Emr0 = 2, Mesh = 7;

    private static byte[] Bytes(params int[] words)
    {
        var result = new byte[words.Length * 4];
        for (var i = 0; i < words.Length; i++)
            BinaryPrimitives.WriteInt32LittleEndian(result.AsSpan(i * 4), words[i]);
        return result;
    }

    /// <summary>
    /// An EMD of two bones and two mesh parts of three vertices and one triangle. The second
    /// part morphs, and there is one animation of one frame.
    /// </summary>
    internal static byte[] Emd()
    {
        // Mask, bone positions (at 28, 12 bytes), then positions (at 40, 20 bytes, 2 sets).
        var morph = Bytes(2, 28, 12, 40, 20, 1, 0).Concat(new byte[12 + 40]).ToArray();
        var edd = Bytes(1 | 4 << 16, 0);
        // Armature at 20, key frames at 32, 2 bones, 24 bytes a key frame.
        var emr = new byte[32 + 24];
        new byte[] { 20, 0, 32, 0, 2, 0, 24, 0 }.CopyTo(emr, 0);
        new byte[] { 1, 0, 8, 0, 0, 0, 9, 0, 1 }.CopyTo(emr, 20);

        // Four objects of 7 words, then 3 vertices, 3 normals, and a triangle for each part.
        int[] triangles = [0, 3, 24, 3, 48, 1, 60];
        int[] quads = [0, 3, 24, 3, 60, 0, 60];
        int[] Shift(int[] x) => [x[0] + 112, x[1], x[2] + 112, x[3], x[4] + 112, x[5], x[6] + 112];
        var mesh = Bytes([0, 0, 4, .. Shift(triangles), .. Shift(quads), .. Shift([0, 3, 24, 3, 72, 1, 60]), .. Shift(quads)])
            .Concat(new byte[24 + 24])
            .Concat(Bytes(0 | 0 << 16, 1 | 1 << 16, 2 | 2 << 16))
            .Concat(new byte[12])
            .Concat(Bytes(0 | 0 << 16, 1 | 1 << 16, 2 | 2 << 16))
            .ToArray();

        byte[][] chunks = [morph, edd, emr, [0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0], [0, 0, 0, 0], mesh];
        var offsets = new int[chunks.Length];
        for (int i = 0, offset = 8; i < chunks.Length; i++)
        {
            offsets[i] = offset;
            offset += chunks[i].Length;
        }
        return Bytes(8 + chunks.Sum(x => x.Length), chunks.Length)
            .Concat(chunks.SelectMany(x => x))
            .Concat(Bytes(offsets))
            .ToArray();
    }

    private static int Word(byte[] data, int offset) => BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(offset));

    private static int Offset(byte[] data, int section) => Word(data, Word(data, 0) + section * 4);

    private static void Patch(byte[] data, int offset, ushort value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(offset), value);

    private static Finding Error(byte[] data, string check, string section) =>
        Assert.Single(EmdStructure.Validate(data), x =>
            x.Check == check && x.Section == section && x.Severity == Severity.Error);

    internal static string Repository(params string[] path)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "biorand.sln")))
            dir = dir.Parent;
        return Path.Combine([dir!.FullName, .. path]);
    }

    [Fact]
    public void A_valid_file_has_no_findings() => Assert.Empty(EmdStructure.Validate(Emd()));

    [Fact]
    public void A_misaligned_offset_is_an_error()
    {
        var data = Emd();
        Patch(data, Word(data, 0) + Edd0 * 4, (ushort)(Offset(data, Edd0) + 2));

        Assert.Contains("aligned", Error(data, "offset", "edd0").Message);
    }

    [Fact]
    public void An_offset_outside_the_file_is_an_error()
    {
        var data = Emd();
        Patch(data, Word(data, 0) + Mesh * 4, 60000);

        Assert.Contains("outside", Error(data, "offset", "mesh").Message);
    }

    [Fact]
    public void Overlapping_sections_are_an_error()
    {
        var data = Emd();
        Patch(data, Word(data, 0) + Emr0 * 4, (ushort)Offset(data, Morph));

        Assert.Contains("overlaps", Error(data, "offset", "emr0").Message);
    }

    [Theory]
    [InlineData(2, "vertex")]
    [InlineData(0, "normal")]
    public void An_out_of_range_polygon_index_is_an_error(int field, string what)
    {
        var data = Emd();
        // The first triangle, after the header, four objects, the vertices and the normals.
        Patch(data, Offset(data, Mesh) + 12 + 112 + 48 + field, 3);

        var finding = Error(data, "polygon-index", "mesh");

        Assert.Equal(0, finding.Part);
        Assert.Contains(what + " 3", finding.Message);
    }

    [Fact]
    public void A_morph_of_more_vertices_than_the_part_has_is_an_error()
    {
        var data = Emd();
        // Four vertices, in one set so that it stays inside the section.
        Patch(data, Offset(data, Morph) + 16, 24);
        Patch(data, Offset(data, Morph) + 20, 0);

        Assert.Equal(1, Error(data, "morph-reference", "morph").Part);
    }

    [Fact]
    public void A_morph_count_past_the_section_is_an_error()
    {
        var data = Emd();
        Patch(data, Offset(data, Morph) + 20, 1000);

        Assert.Equal(1, Error(data, "morph-reference", "morph").Part);
    }

    [Fact]
    public void An_animation_with_the_wrong_bone_count_is_an_error()
    {
        var data = Emd();
        // The second set: key frames only, for three bones.
        var emr = Offset(data, Emr0);
        var second = data.AsSpan(emr, 8).ToArray();
        second[2] = 8;
        second[4] = 3;
        second[6] = 28;
        var at = Offset(data, 4);
        var grown = data[..at].Concat(second).Concat(data[(at + 4)..]).ToArray();
        Patch(grown, 0, (ushort)(Word(data, 0) + 4));
        for (var i = 5; i < 8; i++)
            Patch(grown, Word(grown, 0) + i * 4, (ushort)(Offset(data, i) + 4));

        var finding = Assert.Single(EmdStructure.Validate(grown));

        Assert.Equal(("bone-count", "emr1", Severity.Error), (finding.Check, finding.Section, finding.Severity));
    }

    [Fact]
    public void Every_problem_is_reported()
    {
        var data = Emd();
        Patch(data, Offset(data, Mesh) + 12 + 112 + 48 + 2, 3);
        Patch(data, Offset(data, Morph) + 20, 1000);

        Assert.Equal(2, EmdStructure.Validate(data).Count);
    }

    [Fact]
    public void Damaged_files_do_not_throw()
    {
        var valid = Emd();
        Assert.NotEmpty(EmdStructure.Validate([]));
        for (var i = 0; i + 4 <= valid.Length; i += 2)
        {
            var data = valid.ToArray();
            data.AsSpan(i, 4).Fill(0xFF);
            EmdStructure.Validate(data);
            EmdStructure.Validate(valid[..i]);
        }
    }

    [Fact]
    public void Every_Christmas_EMD_has_no_errors()
    {
        var files = Directory.GetFiles(
            Repository("Christmas Files", "DATAPACKS", "XmasEdition", "data", "re2", "emd"), "*",
            SearchOption.AllDirectories)
            .Where(x => x.EndsWith(".emd", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        Assert.Contains(files, x => x.EndsWith(Path.Combine("[XMAS] Mutant Santa 1", "em030.EMD")));
        Assert.Empty(files.SelectMany(x => EmdStructure.Validate(x)
            .Where(f => f.Severity == Severity.Error)
            .Select(f => $"{x}: {f}")));
    }
}
