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
