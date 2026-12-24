using IntelOrca.Biohazard.Model;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootUvCoverageTests : IDisposable
{
    private const ushort FirstClut = 480 << 6;

    private readonly string _root = Directory.CreateTempSubdirectory("nootuv").FullName;
    private readonly string _pingu;

    public NootUvCoverageTests()
    {
        _pingu = Path.Combine(_root, "pingu.TIM");
        File.WriteAllBytes(_pingu, Tim());
    }

    public void Dispose() => Directory.Delete(_root, true);

    /// <summary>A 256 x 16, 8 bits per pixel TIM of two equal pages, in one colour but for one pixel.</summary>
    private static byte[] Tim(int? otherX = null)
    {
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(16);
        writer.Write(9);
        writer.Write(12 + 512);
        writer.Write(0);
        writer.Write((ushort)256);
        writer.Write((ushort)1);
        writer.Write((ushort)0);
        writer.Write((ushort)0x7FFF);
        writer.Write(new byte[508]);
        writer.Write(12 + 256 * 16);
        writer.Write(0);
        writer.Write((ushort)128);
        writer.Write((ushort)16);
        var pixels = new byte[256 * 16];
        if (otherX is int x)
            pixels[x] = 1;
        writer.Write(pixels);
        return stream.ToArray();
    }

    /// <summary>An EMD of one bone, with one triangle and one quad in each part.</summary>
    private static byte[] Emd(params (byte U, ushort Page, ushort Clut)[] parts)
    {
        var mesh = new Md1.Builder();
        foreach (var (u, page, clut) in parts)
        {
            var part = new Md1.Builder.Part();
            part.Positions.AddRange([new(0, 0, 0), new(10, 0, 0), new(0, 10, 0), new(10, 10, 0)]);
            part.Normals.Add(new(0, 0, 4096));
            part.Triangles.Add(new Md1.Triangle { v1 = 1, v2 = 2 });
            part.TriangleTextures.Add(new Md1.TriangleTexture { u1 = 127, v2 = 15, clutId = FirstClut });
            part.Quads.Add(new Md1.Quad { v1 = 1, v2 = 2, v3 = 3 });
            // Only the last corner varies, so that every corner has to be looked at.
            part.QuadTextures.Add(new Md1.QuadTexture { u3 = u, v3 = 15, page = page, clutId = clut });
            mesh.Parts.Add(part);
        }

        // A skeleton of one bone: its header, position and (empty) list of children.
        byte[] emr = [14, 0, 18, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 4, 0];
        byte[][] chunks = [[], [], emr, [], [], [], [], mesh.ToMesh().Data.ToArray()];

        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(0);
        writer.Write(chunks.Length);
        var offsets = new List<int>();
        foreach (var chunk in chunks)
        {
            offsets.Add((int)stream.Position);
            writer.Write(chunk);
        }
        var directory = (int)stream.Position;
        offsets.ForEach(writer.Write);
        stream.Position = 0;
        writer.Write(directory);
        return stream.ToArray();
    }

    private static (byte, ushort, ushort) Inside => (127, 0, FirstClut);

    private string Skin(byte[] emd, byte[]? tim = null, string name = "skin")
    {
        var skin = Directory.CreateDirectory(Path.Combine(_root, "emd", name)).FullName;
        File.WriteAllBytes(Path.Combine(skin, "EM020.EMD"), emd);
        File.WriteAllBytes(Path.Combine(skin, "EM020.TIM"), tim ?? Tim());
        return skin;
    }

    private (int Exit, string Text) Run(string skin)
    {
        var output = new StringWriter();
        var passed = UvCoverage.RunSkin(skin, _pingu, output);
        var exit = RenderCommand.Run(["--coverage", skin, "--pingu-tim", _pingu]);
        Assert.Equal(passed ? 0 : 1, exit);
        return (exit, output.ToString());
    }

    [Fact]
    public void Polygons_inside_the_region_pass()
    {
        var (exit, text) = Run(Skin(Emd(Inside, Inside)));

        Assert.Equal(0, exit);
        Assert.StartsWith("skin/EM020: PASS (0 of 4 polygons outside", text);
    }

    [Theory]
    [InlineData(128, 0, 0)] // the right half
    [InlineData(127, 1, 0)] // the second page
    [InlineData(127, 0, 1)] // the second palette
    public void One_polygon_outside_fails(byte u, ushort page, int palette)
    {
        var (exit, text) = Run(Skin(Emd((u, page, (ushort)(FirstClut + (palette << 6))))));

        Assert.Equal(1, exit);
        Assert.Contains("FAIL (1 of 2 polygons outside", text);
        Assert.Contains("  part 0: 1 quads: 0", text);
        Assert.DoesNotContain("triangles", text);
    }

    [Fact]
    public void Swap_in_part_outside_fails()
    {
        var (exit, text) = Run(Skin(Emd(Inside, (128, 0, FirstClut))));

        Assert.Equal(1, exit);
        Assert.Contains("  part 1 (swap-in): 1 quads: 0", text);
        Assert.DoesNotContain("part 0", text);
    }

    [Fact]
    public void Other_pixels_on_any_page_fail()
    {
        var (exit, text) = Run(Skin(Emd(Inside), Tim(otherX: 130)));

        Assert.Equal(1, exit);
        Assert.Contains("TIM page 1, palette 0: 1 pixels are not Pingu's", text);
        Assert.DoesNotContain("page 0", text);
    }

    [Theory]
    [InlineData("Tyrant 1")]
    [InlineData("Tyrant 2")]
    [InlineData("Tyrant 3")]
    [InlineData("G Embryo")]
    [InlineData("G Adult")]
    [InlineData("Birkin 1")]
    [InlineData("Birkin 2")]
    [InlineData("Birkin 4")]
    [InlineData("Birkin 5")]
    [InlineData("G5")]
    [InlineData("G5 Tentacle")]
    public void Committed_boss_skin_shows_only_pingu(string name)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        var skin = Path.Combine(root.FullName, "Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd",
            $"[NOOT] Pingu {name}");
        var pingu = Path.Combine(root.FullName, "Christmas Files", "DATAPACKS", "XmasEdition", "data", "re2", "emd",
            "[XMAS] Pingu", "EM020.TIM");
        var output = new StringWriter();

        Assert.True(UvCoverage.RunSkin(skin, pingu, output), output.ToString());
    }

    [Fact]
    public void Boss_mode_tables_only_boss_folders()
    {
        Skin(Emd(Inside), name: "[NOOT] Pingu G Adult");
        Skin(Emd((128, 0, FirstClut)), name: "[NOOT] Pingu Tyrant 1");
        Skin(Emd((128, 0, FirstClut)), name: "[NOOT] Pingu Zombie");
        var emds = Path.Combine(_root, "emd");
        var output = new StringWriter();

        Assert.False(UvCoverage.RunBosses(emds, _pingu, output));
        Assert.Equal(1, RenderCommand.Run(["--coverage-bosses", emds, "--pingu-tim", _pingu]));

        var text = output.ToString();
        Assert.Contains("| [NOOT] Pingu G Adult | 1 | 2 | 0 | 0 | 0 | pass |", text);
        Assert.Contains("| [NOOT] Pingu Tyrant 1 | 1 | 2 | 1 | 0 | 0 | **fail** |", text);
        Assert.DoesNotContain("Zombie", text);
    }
}
