using System.Globalization;
using IntelOrca.Biohazard.Model;
using NootFit;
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
    // Birkin 1, 2, 4 and 5 are not listed: the Birkin uses the Christmas mesh.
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

    /// <summary>
    /// Every model in every boss [NOOT] folder passes the UV coverage check. Models whose ID is in
    /// known-gaps.txt are skipped, as in the likeness gate. See docs/noot/boss-test.md.
    /// </summary>
    [Fact]
    public void Every_boss_noot_skin_passes_uv_coverage()
    {
        var emds = RepoPath("Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd");
        var pinguPath = RepoPath("Christmas Files", "DATAPACKS", "XmasEdition", "data", "re2", "emd",
            "[XMAS] Pingu", "EM020.TIM");
        var pingu = new TimImage(File.ReadAllBytes(pinguPath), pinguPath);
        var gaps = NootLikenessGateTests.KnownGaps();

        var skins = UvCoverage.BossFolders(emds);
        Assert.NotEmpty(skins);

        var failures = new List<string>();
        foreach (var skin in skins)
        {
            foreach (var emdPath in Directory.GetFiles(skin).Order(StringComparer.Ordinal))
            {
                var name = Path.GetFileNameWithoutExtension(emdPath);
                if (!Path.GetExtension(emdPath).Equals(".EMD", StringComparison.OrdinalIgnoreCase) ||
                    !name.StartsWith("EM0", StringComparison.OrdinalIgnoreCase) ||
                    !int.TryParse(name.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var id))
                    continue;
                if (gaps.Contains(id))
                    continue;
                // The Birkin uses the Christmas mesh.
                if (id is 0x30 or 0x31 or 0x33 or 0x34)
                    continue;

                var label = $"{Path.GetFileName(skin)} {name} (0x{id:X2})";
                var timPath = Path.ChangeExtension(emdPath, ".TIM");
                // A model that cannot be read fails, but the others are still checked.
                try
                {
                    var result = UvCoverage.Read(emdPath, timPath, pingu);
                    if (!result.Passed)
                        failures.Add(Describe(label, result));
                }
                catch (Exception ex)
                {
                    failures.Add($"{label}: could not be checked: {ex.Message}");
                }
            }
        }

        Assert.True(failures.Count == 0,
            $"{failures.Count} [NOOT] model(s) fail the UV coverage check:\n{string.Join("\n", failures)}");
    }

    /// <summary>One line for a failing model: its polygons outside by part, then other pixels.</summary>
    private static string Describe(string label, ModelCoverage result)
    {
        var parts = result.Outside.Select(p =>
        {
            var found = new[] { ("triangles", p.Triangles), ("quads", p.Quads) }
                .Where(x => x.Item2.Count != 0)
                .Select(x => $"{x.Item1} {string.Join(", ", x.Item2)}");
            var swap = p.SwapIn ? " (swap-in)" : "";
            return $"part {p.Part}{swap}: {p.Triangles.Count + p.Quads.Count} polygons ({string.Join("; ", found)})";
        });
        var other = result.Other.Select(x => $"TIM page {x.Page}, palette {x.Palette}: {x.Pixels} pixels");
        return $"{label}: {result.OutsidePolygons} of {result.Polygons} polygons outside; " +
            string.Join("; ", parts.Concat(other));
    }

    private static string RepoPath(params string[] parts)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        return Path.Combine([root.FullName, .. parts]);
    }
}
