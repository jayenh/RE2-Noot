using System.Numerics;
using IntelOrca.Biohazard.Model;
using NootFit;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

/// <summary>Merging the boss fitter's triangles into quads. See docs/noot-boss-fitter-quads.md.</summary>
public sealed class NootQuadMergerTests : IDisposable
{
    private const ushort Clut = 480 << 6;

    private readonly string _root = Directory.CreateTempSubdirectory("nootquads").FullName;

    public void Dispose() => Directory.Delete(_root, true);

    private static string Xmas(params string[] path) => NootEmdStructureTests.Repository(
        ["Christmas Files", "DATAPACKS", "XmasEdition", "data", "re2", "emd", .. path]);

    /// <summary>
    /// Two triangles on either side of the edge from (0, 0) to (100, 100), the second with its own
    /// outer corner, page, palette, and texture U and normal where they meet.
    /// </summary>
    private static Md1.Builder.Part Pair(
        Vector3? outer = null, ushort page = 0, ushort clut = Clut, float u = 0, Vector3? normal = null)
    {
        var up = new Vector3(0, 0, 4096);
        Corner At(Vector3 p, float u, Vector3 n) => new(p, n, new Vector2(p.X / 10 + u, p.Y / 10));
        var (a, b) = (Vector3.Zero, new Vector3(100, 100, 0));
        return new Shape([
            new Face(At(a, 0, up), At(new(100, 0, 0), 0, up), At(b, 0, up), Clut, 0),
            new Face(At(a, u, normal ?? up), At(b, u, up), At(outer ?? new(0, 100, 0), u, up), clut, page)
        ]).ToPart(3);
    }

    /// <summary>The faces, each starting from its lowest corner, so that only the winding matters.</summary>
    private static HashSet<Face> Faces(Md1.Builder.Part part) => [.. Shape.FromPart(part, Vector3.Zero).Faces.Select(x =>
        new[] { x, x with { A = x.B, B = x.C, C = x.A }, x with { A = x.C, B = x.A, C = x.B } }
            .MinBy(f => (f.A.Position.X, f.A.Position.Y, f.A.Position.Z)))];

    [Fact]
    public void Two_coplanar_triangles_become_one_quad_with_the_same_surface()
    {
        var before = Pair();
        var part = Pair();

        QuadMerger.Merge(part);

        Assert.Empty(part.Triangles);
        Assert.Empty(part.TriangleTextures);
        Assert.Single(part.Quads);
        Assert.Single(part.QuadTextures);
        Assert.Equal(before.Positions, part.Positions);
        Assert.Equal(before.Normals, part.Normals);
        // Read back as the reader splits quads, with the same corners, texture and winding.
        Assert.Equal(2, Faces(before).Count);
        Assert.Equal(Faces(before), Faces(part));
    }

    public static TheoryData<string> Unmergeable => new(s_unmergeable.Keys);

    private static readonly Dictionary<string, Func<Md1.Builder.Part>> s_unmergeable = new()
    {
        ["not planar"] = () => Pair(outer: new(0, 100, 30)),
        ["folded back"] = () => Pair(outer: new(90, 20, 0)),
        ["concave"] = () => Pair(outer: new(-100, -50, 0)),
        ["straight at a corner"] = () => Pair(outer: new(-100, 0, 0)),
        ["other page"] = () => Pair(page: 1),
        ["other palette"] = () => Pair(clut: Clut + 64),
        ["texture seam"] = () => Pair(u: 20),
        ["shading seam"] = () => Pair(normal: new(4096, 0, 0)),
    };

    [Theory]
    [MemberData(nameof(Unmergeable))]
    public void Other_pairs_stay_triangles(string name)
    {
        var before = s_unmergeable[name]();
        var part = s_unmergeable[name]();

        QuadMerger.Merge(part);

        Assert.Empty(part.Quads);
        Assert.Equal(2, part.Triangles.Count);
        Assert.Equal(before.Triangles, part.Triangles);
        Assert.Equal(before.TriangleTextures, part.TriangleTextures);
    }

    [Fact]
    public void A_triangle_is_only_merged_once()
    {
        // A strip of three: one pair merges and the other triangle is kept.
        var up = new Vector3(0, 0, 4096);
        Corner At(float x, float y) => new(new(x, y, 0), up, new(x / 10, y / 10));
        var part = new Shape([
            new Face(At(0, 0), At(100, 0), At(0, 100), Clut, 0),
            new Face(At(100, 0), At(100, 100), At(0, 100), Clut, 0),
            new Face(At(100, 0), At(200, 0), At(100, 100), Clut, 0)
        ]).ToPart(0);
        var before = Faces(part);

        QuadMerger.Merge(part);

        Assert.Single(part.Quads);
        Assert.Single(part.Triangles);
        Assert.Equal(before, Faces(part));
    }

    private (string Emd, string Tim) Fit(string target, string id, params string[] options)
    {
        var output = Path.Combine(_root, string.Concat(options) + "_");
        Assert.Equal(0, FitCommand.Run([
            "--pingu", Xmas("[XMAS] Pingu", "EM020.EMD"), "--pingu-tim", Xmas("[XMAS] Pingu", "EM020.TIM"),
            "--target", Xmas(target.Split('/')), "--out", output, "--id", id, .. options]));
        return (Path.Combine(output, $"EM0{id}.EMD"), Path.Combine(output, $"EM0{id}.TIM"));
    }

    // Birkin 1, and G5, which has the most morph data.
    [Theory]
    [InlineData("[XMAS] Mutant Santa 1/em030.EMD", "30")]
    [InlineData("[XMAS] Mutant Santa 5/em036.EMD", "36")]
    public void Fitted_boss_is_smaller_with_the_same_vertices_and_surface(string target, string id)
    {
        var (withQuads, tim) = Fit(target, id);
        var (withoutQuads, _) = Fit(target, id, "--quads", "off");
        var (after, before) = (Fitter.ReadEmd(withQuads).Md1, Fitter.ReadEmd(withoutQuads).Md1);
        var (newParts, oldParts) = (after.ToBuilder().Parts, before.ToBuilder().Parts);

        Assert.True(after.Data.Length < before.Data.Length);
        Assert.All(oldParts, x => Assert.Empty(x.Quads));
        Assert.Contains(newParts, x => x.Quads.Count != 0);
        Assert.Equal(oldParts.Count, newParts.Count);
        foreach (var (old, part) in oldParts.Zip(newParts))
        {
            Assert.Equal(old.Positions, part.Positions);
            Assert.Equal(old.Normals, part.Normals);
            Assert.Equal(old.Triangles.Count, part.Triangles.Count + part.Quads.Count * 2);
            Assert.True(Faces(old).SetEquals(Faces(part)));
        }

        Assert.Empty(EmdStructure.Validate(withQuads));
        var pingu = Xmas("[XMAS] Pingu", "EM020.TIM");
        Assert.True(UvCoverage.Read(withQuads, tim, new TimImage(File.ReadAllBytes(pingu), pingu)).Passed);
        Assert.Empty(RenderCommand.Render(withQuads, tim).Score.Failures());
    }

    [Fact]
    public void Quads_option_must_be_on_or_off() =>
        Assert.Equal(1, FitCommand.Run([
            "--pingu", Xmas("[XMAS] Pingu", "EM020.EMD"), "--pingu-tim", Xmas("[XMAS] Pingu", "EM020.TIM"),
            "--target", Xmas("[XMAS] Mutant Santa 1", "em030.EMD"), "--out", _root, "--id", "30", "--quads", "no"]));
}
