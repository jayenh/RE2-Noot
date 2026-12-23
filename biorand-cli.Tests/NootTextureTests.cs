using IntelOrca.Biohazard.Model;
using NootFit;
using NootInventory;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootTextureTests : IDisposable
{
    private readonly string _out = Directory.CreateTempSubdirectory("noottexture").FullName;

    public void Dispose() => Directory.Delete(_out, true);

    private static string Skin(string name)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        return Path.Combine(root.FullName, Inventory.ReferenceDirectory, name);
    }

    private static string PinguEmd => Skin("[XMAS] Pingu/EM020.EMD");
    private static string PinguTim => Skin("[XMAS] Pingu/EM020.TIM");

    private (Md1 Mesh, TimImage Tim) Fit(string id)
    {
        Assert.Equal(0, FitCommand.Run([
            "--pingu", PinguEmd, "--pingu-tim", PinguTim,
            "--target", Skin($"[XMAS] Zombies.Jumpers/EM0{id}.EMD"), "--out", _out, "--id", id]));
        var emd = Path.Combine(_out, $"EM0{id}.EMD");
        return (Fitter.ReadEmd(emd).Md1, ReadTim(Path.ChangeExtension(emd, ".TIM")));
    }

    private static TimImage ReadTim(string path) => new(File.ReadAllBytes(path), path);

    private static void AssertColours(PartAudit part, params TextureRegion[] regions)
    {
        Assert.Equal(0, part.Outside);
        Assert.Equal(regions.Select(x => x.Name).Order(), part.Regions.Keys.Select(x => x.Name).Order());
        Assert.Equal(part.Total!.Texels, part.Regions.Values.Sum(x => x.Texels));
        foreach (var (region, sample) in part.Regions)
        {
            if (region == PinguTexture.Body)
                Assert.Equal(PinguTexture.Black, sample.Average);
            else if (region == PinguTexture.Belly)
                Assert.Equal(PinguTexture.White, sample.Average);
            else if (region == PinguTexture.BeakAndFeet)
                Assert.Equal(PinguTexture.Orange, sample.Average);
            else
                // White rings around black pupils.
                Assert.InRange(sample.Average.R, 100, 160);
        }
    }

    [Fact]
    public void Pingu_dog_samples_the_named_regions()
    {
        var parts = TextureAudit.Read(Fitter.ReadEmd(PinguEmd).Md1, ReadTim(PinguTim));

        Assert.Equal(10, parts.Count);
        AssertColours(parts[0], PinguTexture.Body, PinguTexture.LeftEye, PinguTexture.RightEye, PinguTexture.BeakAndFeet);
        AssertColours(parts[2], PinguTexture.Body, PinguTexture.Belly);
        AssertColours(parts[3], PinguTexture.BeakAndFeet);
        Assert.All(parts, x => Assert.True(x.Pages is [0] && x.Palettes is [0]));
    }

    /// <summary>EM010 has a texture of 2 pages and palettes, and EM01E has 4.</summary>
    [Theory]
    [InlineData("10", 2)]
    [InlineData("1E", 4)]
    public void Fitted_zombie_has_pingus_colours_on_every_page_and_palette(string id, int count)
    {
        var (mesh, tim) = Fit(id);
        Assert.Equal((count * 128, 256, count), (tim.Width, tim.Height, tim.Palettes));

        for (var page = 0; page < count; page++)
        {
            for (var palette = 0; palette < count; palette++)
            {
                var parts = TextureAudit.Read(mesh, tim, page, palette);
                Assert.Equal(17, parts.Count);
                // 16 is the spare for the trunk, and 15 the one for an arm.
                // The belly patch is only on the lower part of the trunk.
                AssertColours(parts[1], PinguTexture.Body, PinguTexture.Belly);
                foreach (var foot in new[] { 4, 7 })
                    AssertColours(parts[foot], PinguTexture.BeakAndFeet);
                foreach (var limb in new[] { 0, 2, 3, 5, 6, 9, 10, 11, 12, 13, 14, 15, 16 })
                    AssertColours(parts[limb], PinguTexture.Body);
                AssertColours(parts[8],
                    PinguTexture.Body, PinguTexture.LeftEye, PinguTexture.RightEye, PinguTexture.BeakAndFeet);
            }
        }
    }

    /// <summary>A TIM with 2 palettes and every pixel's palette index equal to its x, wrapped.</summary>
    private static byte[] MakeTim(int bitsPerPixel, int words, int height)
    {
        var colours = 1 << bitsPerPixel;
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);
        writer.Write(16);
        writer.Write(bitsPerPixel == 4 ? 8 : 9);
        writer.Write(12 + 2 * colours * 2);
        foreach (var x in new[] { 0, 480, colours, 2 })
            writer.Write((ushort)x);
        // The first palette is shades of red and the second of green.
        for (var i = 0; i < colours; i++)
            writer.Write((ushort)(i % 32));
        for (var i = 0; i < colours; i++)
            writer.Write((ushort)(i % 32 << 5));
        writer.Write(12 + words * 2 * height);
        foreach (var x in new[] { 0, 0, words, height })
            writer.Write((ushort)x);
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < words * 2; x++)
                writer.Write((byte)(bitsPerPixel == 8 ? x : (x * 2 % 16) | ((x * 2 + 1) % 16 << 4)));
        }
        return stream.ToArray();
    }

    [Theory]
    [InlineData(4, 512, 256)]
    [InlineData(8, 256, 128)]
    public void Depth_sets_the_pixels_pages_and_palettes(int bitsPerPixel, int width, int pageWidth)
    {
        var tim = new TimImage(MakeTim(bitsPerPixel, 128, 256), "test");

        Assert.Equal((bitsPerPixel, width, 256, 2), (tim.BitsPerPixel, tim.Width, tim.Height, tim.Palettes));
        Assert.Equal(pageWidth, tim.PageWidth);
        for (var x = 0; x < 16; x++)
        {
            Assert.Equal(x, tim.IndexAt(x, 5));
            var shade = (x << 3) | (x >> 2);
            Assert.Equal(new Rgb(shade, 0, 0), tim.ColourAt(x, 5, 0));
            Assert.Equal(new Rgb(0, shade, 0), tim.ColourAt(x, 5, 1));
        }
    }

    [Theory]
    [InlineData(4)]
    [InlineData(8)]
    public void Target_of_either_depth_gets_an_8_bit_pingu_texture(int bitsPerPixel)
    {
        var mesh = Fitter.ReadEmd(PinguEmd).Md1;
        // Both of these targets fill 2 pages of video memory.
        var limits = TextureLimits.Of(MakeTim(bitsPerPixel, 128, 256), "target");
        Assert.Equal(new TextureLimits(256, 256, 2), limits);

        var tim = new TimImage(Texture.Convert(File.ReadAllBytes(PinguTim), PinguTim, limits, mesh), "output");

        Assert.Equal((8, 256, 2), (tim.BitsPerPixel, tim.Width, tim.Palettes));
        AssertColours(TextureAudit.Read(mesh, tim, 1, 1)[3], PinguTexture.BeakAndFeet);
    }

    [Fact]
    public void Unsupported_textures_are_rejected()
    {
        var mesh = Fitter.ReadEmd(PinguEmd).Md1;
        var limits = new TextureLimits(256, 256, 2);
        // The Pingu mesh asks for 8 bits per pixel, so its own texture has to be that.
        Assert.Throws<FitException>(() => Texture.Convert(MakeTim(4, 128, 256), "4-bit", limits, mesh));

        var tim = MakeTim(8, 128, 256);
        Assert.Throws<FitException>(() => new TimImage(tim[..^1], "cut short"));
        tim[4] = 2;
        Assert.Throws<FitException>(() => new TimImage(tim, "16-bit"));
    }

    [Fact]
    public void Audit_counts_texels_outside_the_tim()
    {
        var parts = TextureAudit.Read(Fitter.ReadEmd(PinguEmd).Md1, ReadTim(PinguTim), page: 2);
        Assert.All(parts, x => Assert.True(x.Outside > 0 && x.Total == null && x.Regions.Count == 0));
    }

    [Fact]
    public void Audit_command_checks_its_arguments()
    {
        Assert.Equal(0, FitCommand.Run(["--audit", PinguEmd, "--tim", PinguTim]));
        Assert.Equal(0, FitCommand.Run(["--audit", PinguEmd, "--tim", PinguTim, "--page", "1"]));
        Assert.Equal(1, FitCommand.Run(["--audit", PinguEmd]));
        Assert.Equal(1, FitCommand.Run(["--audit", PinguEmd, "--tim", PinguTim, "--page", "x"]));
        Assert.Equal(1, FitCommand.Run(["--audit", PinguEmd, "--tim", PinguEmd]));
    }
}
