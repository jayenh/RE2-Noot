using System.Numerics;
using IntelOrca.Biohazard.Model;
using NootFit;
using NootInventory;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootFitTests : IDisposable
{
    private const string Zombie = "[XMAS] Zombies.Jumpers/EM010";
    private const string RedLicker = "[XMAS] Yeti/EM022";
    private const string GreyLicker = "[XMAS] Elf 2/em024";
    private const string Tyrant = "[XMAS] Giga Santa/em02a";
    private const string Spider = "[XMAS] Turkey/EM025";
    // Its TIM is half the width of Pingu's.
    private const string Crow = "[XMAS] Robin/em021";

    private readonly string _out = Directory.CreateTempSubdirectory("nootfit").FullName;

    public void Dispose() => Directory.Delete(_out, true);

    /// <summary>Finds a file in the Christmas pack, ignoring case.</summary>
    private static string Skin(string name)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        var path = Path.Combine(root.FullName, Inventory.ReferenceDirectory, name);
        return Directory.EnumerateFiles(Path.GetDirectoryName(path)!)
            .Single(x => Path.GetFileName(x).Equals(Path.GetFileName(path), StringComparison.OrdinalIgnoreCase));
    }

    private int Run(string target, string id, string? pinguTim = null) => FitCommand.Run([
        "--pingu", Skin("[XMAS] Pingu/EM020.EMD"),
        "--pingu-tim", pinguTim ?? Skin("[XMAS] Pingu/EM020.TIM"),
        "--target", target,
        "--out", _out,
        "--id", id]);

    [Theory]
    [InlineData(Zombie, "10")]
    [InlineData(RedLicker, "0x22")]
    [InlineData(GreyLicker, "24")]
    [InlineData(Crow, "21")]
    public void Output_is_pingu_on_the_targets_skeleton(string name, string id)
    {
        var targetPath = Skin(name + ".EMD");
        Assert.Equal(0, Run(targetPath, id));

        var emdPath = Path.Combine(_out, $"EM0{id[^2..]}.EMD");
        var target = new EmdFile(BioVersion.Biohazard2, targetPath);
        var output = new EmdFile(BioVersion.Biohazard2, emdPath);

        // Everything before the mesh, which is the last section, is unchanged.
        Assert.Equal(8, output.NumChunks);
        for (var i = 0; i < 7; i++)
            Assert.Equal(target.GetChunk<object>(i).GetType(), output.GetChunk<object>(i).GetType());
        var meshOffset = 8 + target.GetMorph(0).Data.Length +
            Enumerable.Range(0, 3).Sum(i => target.GetEmr(i).Data.Length + target.GetEdd(i).Data.Length);
        Assert.Equal(
            File.ReadAllBytes(targetPath)[8..meshOffset],
            File.ReadAllBytes(emdPath)[8..meshOffset]);

        var before = EnemyModel.Read(targetPath, name);
        var after = EnemyModel.Read(emdPath, name);
        Assert.Equal(before.Skeleton, after.Skeleton);
        Assert.Equal(before.AnimationsPerSet, after.AnimationsPerSet);

        // These targets are the ones that the inventory was measured from.
        AssertHeight(before.BoundingSize!.Y, after.BoundingSize!.Y);

        var mesh = output.Md1.ToBuilder();
        Assert.Equal(target.Md1.NumParts, mesh.Parts.Count);
        Assert.All(mesh.Parts, x => Assert.NotEmpty(x.Triangles));
        Fitter.CheckLimits(mesh);

        var tim = TextureLimits.Of(File.ReadAllBytes(Path.ChangeExtension(emdPath, ".TIM")), "output");
        var limits = TextureLimits.Of(File.ReadAllBytes(Skin(name + ".TIM")), "target");
        Assert.True(tim.Width <= limits.Width && tim.Height <= limits.Height && tim.Palettes <= limits.Palettes);
    }

    private static void AssertHeight(int expected, int actual) =>
        Assert.InRange(actual, expected * 0.98f, expected * 1.02f);

    /// <summary>The bounds of the unposed mesh on each bone.</summary>
    private static Box[] BoneBoxes(EmdFile emd)
    {
        var emr = emd.GetEmr(0);
        var parts = emd.Md1.ToBuilder().Parts;
        return Enumerable.Range(0, emr.NumParts).Select(i =>
        {
            var joint = emr.GetFinalPosition(i);
            return Box.Around(parts[i].Positions.Select(Shape.ToVector)).Offset(new(joint.x, joint.y, joint.z));
        }).ToArray();
    }

    [Theory]
    [InlineData(Zombie)]
    [InlineData(RedLicker)]
    [InlineData(GreyLicker)]
    [InlineData(Tyrant)]
    public void Pingu_is_as_tall_as_the_target_on_its_floor_and_not_stretched_thin(string name)
    {
        var emd = Fitter.ReadEmd(Skin(name + ".EMD"));
        var before = Box.Around(BoneBoxes(emd));
        var model = EnemyModel.Read(Skin(name + ".EMD"), name).BoundingSize!;

        var scale = Fitter.Fit(PinguModel.Read(Skin("[XMAS] Pingu/EM020.EMD")), emd, model);
        var after = Box.Around(BoneBoxes(emd));

        AssertHeight(model.Y, (int)after.Size.Y);
        // +Y is down, so the floor is the largest Y.
        Assert.InRange(after.Max.Y, before.Max.Y - 1, before.Max.Y + 1);
        Assert.InRange(scale.Width / scale.Uniform, 1, Fitter.MaxWidthStretch + 0.001f);
        Assert.InRange(scale.Depth / scale.Uniform, 1, Fitter.MaxWidthStretch + 0.001f);
    }

    [Fact]
    public void Zombie_body_keeps_pingus_width()
    {
        var emd = Fitter.ReadEmd(Skin(Zombie + ".EMD"));
        var size = EnemyModel.Read(Skin(Zombie + ".EMD"), Zombie).BoundingSize!;
        var pingu = PinguModel.Read(Skin("[XMAS] Pingu/EM020.EMD"));

        var scale = Fitter.Fit(pingu, emd, size);

        // Bones 0 and 1 are the trunk, and turning Pingu upright keeps his width on Z.
        var boxes = BoneBoxes(emd);
        var width = Box.Around([boxes[0], boxes[1]]).Size.Z;
        var expected = pingu.Torso.Bounds.Size.Z * scale.Width;
        Assert.InRange(width, expected - 2, expected + 2);
    }

    [Fact]
    public void Narrower_texture_keeps_its_pixels_and_palette()
    {
        Assert.Equal(0, Run(Skin(Crow + ".EMD"), "21"));

        var source = new TimFile(Skin("[XMAS] Pingu/EM020.TIM"));
        var output = new TimFile(Path.Combine(_out, "EM021.TIM"));
        Assert.Equal(128, output.Width);
        Assert.Equal(source.GetPalette(0), output.GetPalette(0));
        for (var y = 0; y < output.Height; y++)
        {
            for (var x = 0; x < output.Width; x++)
                Assert.Equal(source.GetRawPixel(x, y), output.GetRawPixel(x, y));
        }
    }

    [Fact]
    public void Morph_data_only_reaches_unused_vertices()
    {
        Assert.Equal(0, Run(Skin(RedLicker + ".EMD"), "22"));

        // The licker's morph section has 79 positions for its spare part.
        var part = new EmdFile(BioVersion.Biohazard2, Path.Combine(_out, "EM022.EMD")).Md1.ToBuilder().Parts[22];
        Assert.All(part.Triangles, x => Assert.True(Math.Min(x.v0, Math.Min(x.v1, x.v2)) >= 79));
    }

    [Fact]
    public void Zombie_has_a_head_wings_and_feet()
    {
        var path = Skin(Zombie + ".EMD");
        var emr = new EmdFile(BioVersion.Biohazard2, path).GetEmr(0);
        var parts = new EmdFile(BioVersion.Biohazard2, path).Md1.ToBuilder().Parts;
        var boxes = Enumerable.Range(0, emr.NumParts).Select(i =>
        {
            var joint = emr.GetFinalPosition(i);
            return (Box?)Box.Around(parts[i].Positions.Select(Shape.ToVector)).Offset(new(joint.x, joint.y, joint.z));
        }).ToArray();

        var plan = BodyPlan.Create(EnemyModel.Read(path, path).Skeleton.Parents, boxes);

        Assert.Equal(8, plan.Head);
        Assert.Equal([0, 1], plan.Torso.Order());
        Assert.Equal([[9, 10, 11], [12, 13, 14]], plan.Arms);
        Assert.Equal([2, 3, 5, 6], plan.Legs.Order());
        Assert.Equal([4, 7], plan.Feet.Order());
        Assert.Empty(plan.Other);
    }

    /// <summary>The share of a shape's surface that is drawn from each region of the Pingu texture.</summary>
    private static Dictionary<TextureRegion, float> Coverage(Shape shape)
    {
        const int steps = 32;
        var areas = new Dictionary<TextureRegion, float>();
        foreach (var face in shape.Faces)
        {
            var (a, b, c) = (face.A, face.B, face.C);
            var area = Vector3.Cross(b.Position - a.Position, c.Position - a.Position).Length() / 2;
            for (var i = 0; i < steps; i++)
            {
                for (var j = 0; i + j < steps; j++)
                {
                    var uv = a.Uv + (b.Uv - a.Uv) * ((i + 1 / 3f) / steps) + (c.Uv - a.Uv) * ((j + 1 / 3f) / steps);
                    var region = PinguTexture.RegionAt((int)MathF.Round(uv.X), (int)MathF.Round(uv.Y))!;
                    areas[region] = areas.GetValueOrDefault(region) + area;
                }
            }
        }
        var total = areas.Values.Sum();
        return areas.ToDictionary(x => x.Key, x => x.Value / total);
    }

    private static Shape[] BoneShapes(EmdFile emd)
    {
        var emr = emd.GetEmr(0);
        var parts = emd.Md1.ToBuilder().Parts;
        return Enumerable.Range(0, emr.NumParts).Select(i =>
        {
            var joint = emr.GetFinalPosition(i);
            return Shape.FromPart(parts[i], new(joint.x, joint.y, joint.z));
        }).ToArray();
    }

    /// <summary>The bones are those of a zombie, a licker and the spider, which has whole legs in one part.</summary>
    [Theory]
    [InlineData(Zombie, "10", new[] { 9, 10, 11, 12, 13, 14 }, new[] { 4, 7 }, new[] { 0, 1 }, 8)]
    [InlineData(RedLicker, "22", new[] { 4, 5, 6, 11, 12, 13 }, new[] { 16, 20 }, new[] { 0, 2 }, 8)]
    [InlineData(Spider, "25", new[] { 16 }, new[] { 9, 17 }, new[] { 0 }, 8)]
    public void Pingu_is_black_with_a_small_belly_and_big_orange_feet(
        string name, string id, int[] arms, int[] feet, int[] torso, int head)
    {
        Assert.Equal(0, Run(Skin(name + ".EMD"), id));
        var target = Fitter.ReadEmd(Skin(name + ".EMD"));
        var output = Fitter.ReadEmd(Path.Combine(_out, $"EM0{id}.EMD"));
        Assert.Equal(target.GetEmr(0).NumParts, output.GetEmr(0).NumParts);
        Assert.Equal(target.Md1.NumParts, output.Md1.NumParts);

        var bones = BoneShapes(output);
        var pingu = PinguModel.Read(Skin("[XMAS] Pingu/EM020.EMD"));
        var body = Shape.Join([.. torso.Select(x => bones[x])]);

        var trunk = Coverage(body);
        Assert.InRange(trunk[PinguTexture.Belly], 0.05f, 0.2f);
        Assert.Equal(1, trunk[PinguTexture.Belly] + trunk[PinguTexture.Body], 0.001f);

        var wingUvs = pingu.Wings.SelectMany(x => x.Faces).SelectMany(x => x.Corners).Select(x => x.Uv).ToArray();
        var wingArea = (Min: wingUvs.Aggregate(Vector2.Min), Max: wingUvs.Aggregate(Vector2.Max));
        foreach (var arm in arms)
        {
            // Taken from the wings, not the plain shape, which has a single UV.
            var uvs = bones[arm].Faces.SelectMany(x => x.Corners).Select(x => x.Uv).Distinct().ToArray();
            Assert.True(uvs.Length > 1);
            Assert.All(uvs, uv => Assert.Equal(uv, Vector2.Clamp(uv, wingArea.Min, wingArea.Max)));
        }

        // Any leg above the foot is black.
        var ratio = pingu.Feet[0].Bounds.Size.Z / pingu.Torso.Bounds.Size.Z;
        foreach (var foot in feet)
        {
            var orange = new Shape(bones[foot].Faces.Where(x => x.A.Uv.Y >= PinguTexture.BeakAndFeet.Top));
            Assert.Equal(1, Coverage(orange)[PinguTexture.BeakAndFeet], 0.001f);
            Assert.InRange(orange.Bounds.Max.Y, bones[foot].Bounds.Max.Y - 1, bones[foot].Bounds.Max.Y);
            Assert.InRange(orange.Bounds.Size.Z / body.Bounds.Size.Z, ratio * 0.95f, ratio * 1.05f);
        }

        Assert.True(Coverage(bones[head]).Keys.ToHashSet().SetEquals(
            [PinguTexture.Body, PinguTexture.LeftEye, PinguTexture.RightEye, PinguTexture.BeakAndFeet]));
        foreach (var other in Enumerable.Range(0, bones.Length).Except([.. torso, .. feet, head]))
            Assert.Equal([PinguTexture.Body], Coverage(bones[other]).Keys);
    }

    [Fact]
    public void Belly_patch_is_on_the_front_and_the_same_on_both_sides()
    {
        var torso = PinguModel.Read(Skin("[XMAS] Pingu/EM020.EMD")).Torso;
        var white = torso.Faces.Where(x => x.Corners.Any(c => c.Uv.Y >= PinguTexture.Belly.Top)).ToArray();

        Assert.NotEmpty(white);
        // He lies on his front, so that is down (+Y).
        Assert.All(white, x => Assert.True(x.Corners.All(c => c.Position.Y > torso.Bounds.Centre.Y)));
        var middle = white.SelectMany(x => x.Corners).MaxBy(x => x.Uv.Y).Position.Z;
        var sides = white.ToLookup(x => x.Corners.Average(c => c.Position.Z) > middle);
        Assert.Equal(sides[false].Count(), sides[true].Count());
    }

    [Fact]
    public void Limits_are_enforced()
    {
        var part = new Md1.Builder.Part();
        part.Positions.AddRange(new Md1.Vector[Fitter.MaxPartVertices + 1]);
        var mesh = new Md1.Builder();
        mesh.Parts.Add(part);
        var ex = Assert.Throws<FitException>(() => Fitter.CheckLimits(mesh));
        Assert.Contains($"limit is {Fitter.MaxPartVertices}", ex.Message);

        part.Positions.Clear();
        part.Triangles.AddRange(new Md1.Triangle[Fitter.MaxPolygons + 1]);
        ex = Assert.Throws<FitException>(() => Fitter.CheckLimits(mesh));
        Assert.Contains($"limit is {Fitter.MaxPolygons}", ex.Message);

        part.Triangles.Clear();
        Assert.Throws<FitException>(() => Fitter.CheckLimits(mesh));
    }

    [Fact]
    public void Texture_that_does_not_fit_is_rejected()
    {
        var path = Skin("[XMAS] Pingu/EM020.TIM");
        var mesh = new EmdFile(BioVersion.Biohazard2, Skin("[XMAS] Pingu/EM020.EMD")).Md1;

        Assert.Throws<FitException>(() =>
            Texture.Convert(File.ReadAllBytes(path), path, new TextureLimits(64, 256, 1), mesh));
        Assert.Throws<FitException>(() =>
            Texture.Convert(File.ReadAllBytes(path), path, new TextureLimits(128, 256, 0), mesh));
    }

    [Fact]
    public void Failure_writes_nothing()
    {
        var empty = Path.Combine(_out, "empty");
        File.WriteAllBytes(empty, []);

        Assert.Equal(1, Run(empty, "10"));
        Assert.Equal(1, Run(Skin(Zombie + ".EMD"), "10", pinguTim: empty));
        Assert.Equal(1, Run(Skin(Zombie + ".EMD"), "zz"));
        Assert.Equal([empty], Directory.EnumerateFileSystemEntries(_out));
    }

    [Fact]
    public void Output_cannot_replace_the_target()
    {
        var target = Path.Combine(_out, "EM010.EMD");
        File.Copy(Skin(Zombie + ".EMD"), target);

        Assert.Equal(1, Run(target, "10"));
        Assert.Equal(File.ReadAllBytes(Skin(Zombie + ".EMD")), File.ReadAllBytes(target));
    }
}
