using System.Numerics;
using IntelOrca.Biohazard.Model;
using NootFit;
using NootInventory;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

/// <summary>Fits every boss to its Christmas model, and checks the result rather than the committed skins.</summary>
public sealed class NootBossFitTests(NootBossFitTests.Bosses bosses) : IClassFixture<NootBossFitTests.Bosses>
{
    private static readonly Dictionary<int, string> s_targets = new()
    {
        [0x27] = "[XMAS] Presents",
        [0x28] = "[XMAS] G Santa",
        [0x2A] = "[XMAS] Giga Santa",
        [0x2B] = "[XMAS] Super Santa",
        [0x2C] = "[XMAS] Super Santa",
        [0x30] = "[XMAS] Mutant Santa 1",
        [0x31] = "[XMAS] Mutant Santa 2",
        [0x33] = "[XMAS] Mutant Santa 3",
        [0x34] = "[XMAS] Mutant Santa 4",
        [0x36] = "[XMAS] Mutant Santa 5",
        [0x37] = "[XMAS] Mutant Santa 5",
    };

    public static TheoryData<int> Ids => new(s_targets.Keys);

    /// <summary>Fits each boss once for all the tests.</summary>
    public sealed class Bosses : IDisposable
    {
        private readonly string _out = Directory.CreateTempSubdirectory("nootbossfit").FullName;

        public Bosses()
        {
            foreach (var id in s_targets.Keys)
            {
                Assert.Equal(0, FitCommand.Run([
                    "--pingu", PinguEmd, "--pingu-tim", Path.ChangeExtension(PinguEmd, ".TIM"),
                    "--target", Target(id), "--out", _out, "--id", $"{id:X2}"]));
            }
        }

        public string Emd(int id) => Path.Combine(_out, $"EM0{id:X2}.EMD");
        public string Tim(int id) => Path.ChangeExtension(Emd(id), ".TIM");
        public void Dispose() => Directory.Delete(_out, true);
    }

    private static string Reference
    {
        get
        {
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
                root = root.Parent!;
            return Path.Combine(root.FullName, Inventory.ReferenceDirectory);
        }
    }

    private static string PinguEmd => Path.Combine(Reference, "[XMAS] Pingu", "EM020.EMD");

    private static string Target(int id) => Directory.EnumerateFiles(Path.Combine(Reference, s_targets[id]))
        .Single(x => Path.GetFileName(x).Equals($"EM0{id:X2}.EMD", StringComparison.OrdinalIgnoreCase));

    private static TimImage ReadTim(string path) => new(File.ReadAllBytes(path), path);

    /// <summary>The unposed mesh of each bone.</summary>
    private static Shape[] Bones(EmdFile emd)
    {
        var emr = emd.GetEmr(0);
        var parts = emd.Md1.ToBuilder().Parts;
        return Enumerable.Range(0, emr.NumParts).Select(i =>
        {
            var joint = emr.GetFinalPosition(i);
            return Shape.FromPart(parts[i], new(joint.x, joint.y, joint.z));
        }).ToArray();
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Whole_tim_is_pingu(int id)
    {
        var pingu = ReadTim(Path.ChangeExtension(PinguEmd, ".TIM"));
        var tim = ReadTim(bosses.Tim(id));
        var old = Directory.EnumerateFiles(Path.GetDirectoryName(Target(id))!)
            .Single(x => Path.GetFileName(x).Equals($"EM0{id:X2}.TIM", StringComparison.OrdinalIgnoreCase));
        var limits = TextureLimits.Of(File.ReadAllBytes(old), old);
        Assert.Equal((limits.Width, limits.Height, limits.Palettes), (tim.Width, tim.Height, tim.Palettes));

        // Every pixel of every page is what Pingu's own page has there, whichever palette is used.
        for (var palette = 0; palette < tim.Palettes; palette++)
        {
            for (var y = 0; y < tim.Height; y++)
            {
                for (var x = 0; x < tim.Width; x++)
                {
                    if (pingu.ColourAt(x % TextureLimits.PageWidth, y, 0) != tim.ColourAt(x, y, palette))
                        Assert.Fail($"Pixel {x}, {y} with palette {palette} is not Pingu's.");
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Every_part_and_spare_samples_only_pingu(int id)
    {
        var emd = Fitter.ReadEmd(bosses.Emd(id));
        var audit = TextureAudit.Read(emd.Md1, ReadTim(bosses.Tim(id)));

        Assert.Equal(Fitter.ReadEmd(Target(id)).Md1.NumParts, audit.Count);
        foreach (var part in audit)
        {
            Assert.True(part.Pages is [0] && part.Palettes is [0] && part.Outside == 0);
            Assert.Equal(part.Total!.Texels, part.Regions.Values.Sum(x => x.Texels));
            foreach (var (region, colour) in new[] {
                (PinguTexture.Body, PinguTexture.Black),
                (PinguTexture.Belly, PinguTexture.White),
                (PinguTexture.BeakAndFeet, PinguTexture.Orange) })
            {
                if (part.Regions.TryGetValue(region, out var sample))
                    Assert.Equal(colour, sample.Average);
            }
        }
        // The belly is on the body's bone.
        Assert.Contains(PinguTexture.Belly, audit[BossPlan.For(id)!.Body].Regions.Keys);
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Only_the_mesh_changes(int id)
    {
        var target = Fitter.ReadEmd(Target(id));
        var meshOffset = 8 + target.GetMorph(0).Data.Length +
            Enumerable.Range(0, 3).Sum(i => target.GetEmr(i).Data.Length + target.GetEdd(i).Data.Length);

        Assert.Equal(File.ReadAllBytes(Target(id))[8..meshOffset], File.ReadAllBytes(bosses.Emd(id))[8..meshOffset]);
        Fitter.CheckLimits(Fitter.ReadEmd(bosses.Emd(id)).Md1.ToBuilder());
    }

    [Theory]
    [MemberData(nameof(Ids))]
    public void Looks_like_pingu_when_posed(int id) =>
        Assert.Empty(RenderCommand.Render(bosses.Emd(id), bosses.Tim(id)).Score.Failures());

    [Theory]
    [MemberData(nameof(Ids))]
    public void Proportions_stay_chunky(int id)
    {
        var emd = Fitter.ReadEmd(Target(id));
        var size = EnemyModel.Read(Target(id), "").BoundingSize!;

        var scale = Fitter.Fit(PinguModel.Read(PinguEmd), emd, size, id);

        Assert.InRange(scale.Width / scale.Uniform, 1, BossFit.MaxWidthStretch + 0.001f);
        Assert.InRange(scale.Depth / scale.Uniform, 1, BossFit.MaxWidthStretch + 0.001f);
        var belly = Bones(emd)[BossPlan.For(id)!.Body];
        var white = new Shape(belly.Faces.Where(x => x.Corners.Any(c => c.Uv.Y is > 170 and < 219)));
        Assert.NotEmpty(white.Faces);
        Assert.True(white.Bounds.Size.Z < belly.Bounds.Size.Z * 0.75f);
    }

    [Theory]
    [InlineData(0x2A)]
    [InlineData(0x30)]
    [InlineData(0x31)]
    [InlineData(0x33)]
    public void Standing_boss_is_as_tall_as_its_target_with_no_gap_at_the_neck(int id)
    {
        var plan = BossPlan.For(id)!;
        var bones = Bones(Fitter.ReadEmd(bosses.Emd(id)));
        var target = Box.Around(Bones(Fitter.ReadEmd(Target(id))).Where(x => x.Faces.Count != 0).Select(x => x.Bounds));

        var (head, body) = (bones[plan.Head].Bounds, bones[plan.Body].Bounds);
        var skull = bones[plan.Head].Components().MaxBy(x => x.Bounds.Volume)!.Bounds;
        Assert.InRange(target.Max.Y - head.Min.Y, target.Size.Y * 0.97f, target.Size.Y * 1.03f);
        Assert.True(body.Min.Y < skull.Centre.Y);
        // Both feet are on the ground and show on either side of the body's middle.
        var feet = plan.Feet.Select(x => bones[x].Bounds).ToArray();
        Assert.All(feet, x => Assert.InRange(x.Max.Y, target.Max.Y - 5, target.Max.Y + 5));
        Assert.True(MathF.Sign(feet[0].Centre.Z - body.Centre.Z) != MathF.Sign(feet[1].Centre.Z - body.Centre.Z));
    }

    [Fact]
    public void Embryo_is_not_shown_upside_down_in_its_roll()
    {
        // Upside down and from behind, none of the white of its eyes and belly can be seen.
        var score = RenderCommand.Render(bosses.Emd(0x27), bosses.Tim(0x27)).Score;
        Assert.InRange(score.White, 0.05, 0.22);
    }

    [Fact]
    public void Birkin_5_has_its_face_in_front_of_its_body()
    {
        var bones = Bones(Fitter.ReadEmd(bosses.Emd(0x34)));
        var head = bones[26];
        var eyes = head.Faces.Where(x => PinguTexture.ShowsEye(x.Corners.Select(c => c.Uv))).SelectMany(x => x.Corners);

        Assert.True(eyes.Average(x => x.Position.X) > bones[10].Bounds.Max.X);
        Assert.Equal(head.Bounds.Max.X, bones.Max(x => x.Bounds.Max.X));
    }

    [Fact]
    public void G5_morphing_part_is_a_whole_pingu_the_size_of_the_old_one()
    {
        var old = Box.Around(Fitter.ReadEmd(Target(0x36)).Md1.ToBuilder().Parts[2].Positions.Select(Shape.ToVector));
        var part = Shape.FromPart(Fitter.ReadEmd(bosses.Emd(0x36)).Md1.ToBuilder().Parts[2], Vector3.Zero);

        Assert.InRange(part.Bounds.Max.Y, old.Max.Y - old.Size.Y * 0.03f, old.Max.Y + 1);
        Assert.InRange(part.Bounds.Size.Y, old.Size.Y * 0.95f, old.Size.Y * 1.01f);
        Assert.InRange(part.Bounds.Size.Z, old.Size.Z * 0.9f, old.Size.Z * 1.1f);

        // Merging vertices to make room for the morph leaves the eyes as they are in the body.
        static Vector2[] Eyes(Shape shape) => [.. shape.Faces
            .Where(x => PinguTexture.ShowsEye(x.Corners.Select(c => c.Uv)))
            .SelectMany(x => x.Corners).Select(x => x.Uv).Distinct().OrderBy(x => x.X).ThenBy(x => x.Y)];
        Assert.Equal(Eyes(PinguModel.Read(PinguEmd).Head), Eyes(part));

        for (var set = 0; set < 5; set++)
            Assert.Empty(RenderCommand.RenderMorph(bosses.Emd(0x36), bosses.Tim(0x36), 2, set).Score.Failures());
    }

    [Fact]
    public void Birkin_1_spares_are_small_closed_shapes()
    {
        var target = Fitter.ReadEmd(Target(0x30));
        var emd = Fitter.ReadEmd(bosses.Emd(0x30));
        var (old, parts) = (target.Md1.ToBuilder().Parts, emd.Md1.ToBuilder().Parts);
        var bones = emd.GetEmr(0).NumParts;

        Assert.Equal(old.Count, parts.Count);
        Assert.Equal(19, parts.Count);
        for (var i = bones; i < parts.Count; i++)
        {
            var part = parts[i];
            // All but the last 6 vertices are unused, and there are enough for the morph data.
            var reserved = part.Positions.Count - 6;
            Assert.Equal(8, part.Triangles.Count);
            Assert.Empty(part.Quads);
            Assert.True(reserved >= old[i].Positions.Count);
            Assert.All(part.Triangles, x => Assert.True(Math.Min(x.v0, Math.Min(x.v1, x.v2)) >= reserved));

            // The same size as the old part, with the vertices kept for the morph at its centre.
            var shape = Shape.FromPart(part, Vector3.Zero);
            var (box, was) = (shape.Bounds, Box.Around(old[i].Positions.Select(Shape.ToVector)));
            Assert.True(Vector3.Distance(box.Min, was.Min) < 2 && Vector3.Distance(box.Max, was.Max) < 2);
            Assert.All(part.Positions.Take(reserved), x => Assert.True(Vector3.Distance(Shape.ToVector(x), box.Centre) < 2));

            // Closed: every edge is shared with one face that runs along it the other way.
            var edges = shape.Faces
                .SelectMany(x => new[] { (x.A.Position, x.B.Position), (x.B.Position, x.C.Position), (x.C.Position, x.A.Position) })
                .ToHashSet();
            Assert.Equal(24, edges.Count);
            Assert.All(edges, x => Assert.Contains((x.Item2, x.Item1), edges));
            Assert.All(shape.Faces, x => Assert.True(Vector3.Dot(
                Vector3.Cross(x.B.Position - x.A.Position, x.C.Position - x.A.Position), x.A.Position - box.Centre) > 0));
        }
    }

    [Fact]
    public void Birkin_1_is_smaller_than_with_wings_and_bodies_as_spares_and_still_valid()
    {
        // The bytes of its mesh, with quads, when its spares were wings and bodies.
        const int before = 60412;
        var (emd, tim) = (bosses.Emd(0x30), bosses.Tim(0x30));

        Assert.True(Fitter.ReadEmd(emd).Md1.Data.Length < before);
        // This includes that the morph data only moves vertices that each part has.
        Assert.Empty(EmdStructure.Validate(emd));
        Assert.True(UvCoverage.Read(emd, tim, ReadTim(Path.ChangeExtension(PinguEmd, ".TIM"))).Passed);
        Assert.Empty(RenderCommand.Render(emd, tim).Score.Failures());
    }

    [Fact]
    public void Claws_and_tails_are_shaped_pieces_as_big_as_the_old_ones()
    {
        foreach (var (id, bones) in new[] { (0x2B, BossPlan.For(0x2B)!.Claws), (0x28, BossPlan.For(0x28)!.Tail) })
        {
            var before = Bones(Fitter.ReadEmd(Target(id)));
            var after = Bones(Fitter.ReadEmd(bosses.Emd(id)));
            Assert.All(bones, bone => Assert.True(
                after[bone].Bounds.LongestSide >= before[bone].Bounds.LongestSide - 2));
        }
    }

    [Fact]
    public void Wrong_skeleton_is_refused()
    {
        var emd = Fitter.ReadEmd(Target(0x2A));
        Assert.Throws<FitException>(() =>
            Fitter.Fit(PinguModel.Read(PinguEmd), emd, new BoundingSize(1000, 1000, 1000), 0x2B));
    }

    [Fact]
    public void Regular_enemies_have_no_boss_plan()
    {
        foreach (var id in Enumerable.Range(0x10, 0x30).Except(s_targets.Keys))
            Assert.Null(BossPlan.For(id));
    }
}
