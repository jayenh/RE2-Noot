using System.Buffers.Binary;
using IntelOrca.Biohazard.Model;
using NootInventory;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootRenderTests : IDisposable
{
    private readonly string _out = Directory.CreateTempSubdirectory("nootrender").FullName;

    public void Dispose() => Directory.Delete(_out, true);

    private static string PinguDirectory()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        return Path.Combine(root.FullName, Inventory.ReferenceDirectory, "[XMAS] Pingu");
    }

    private static string PinguEmd => Path.Combine(PinguDirectory(), "EM020.EMD");
    private static string PinguTim => Path.Combine(PinguDirectory(), "EM020.TIM");

    /// <summary>A skin folder holding the Pingu dog, with every palette entry white.</summary>
    private string WhiteSkin()
    {
        var skin = Directory.CreateDirectory(Path.Combine(_out, "white")).FullName;
        File.Copy(PinguEmd, Path.Combine(skin, "EM020.EMD"));
        var tim = File.ReadAllBytes(PinguTim);
        var colours = BinaryPrimitives.ReadUInt16LittleEndian(tim.AsSpan(16)) *
            BinaryPrimitives.ReadUInt16LittleEndian(tim.AsSpan(18));
        for (var i = 0; i < colours; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(tim.AsSpan(20 + i * 2), 0x7FFF);
        File.WriteAllBytes(Path.Combine(skin, "EM020.TIM"), tim);
        return skin;
    }

    [Fact]
    public void Pingu_passes_against_the_reference_measured_from_it()
    {
        var score = RenderCommand.Render(PinguEmd, PinguTim).Score;

        Assert.Equal(Score.Reference.Black, score.Black, 0.001);
        Assert.Equal(Score.Reference.White, score.White, 0.001);
        Assert.Equal(Score.Reference.Orange, score.Orange, 0.001);
        Assert.Empty(score.Failures());
    }

    [Fact]
    public void Command_writes_both_views_and_a_passing_report()
    {
        Assert.Equal(0, RenderCommand.Run(["--skin", PinguDirectory(), "--out", _out]));

        foreach (var view in new[] { "side", "front" })
        {
            var png = File.ReadAllBytes(Path.Combine(_out, $"EM020-{view}.png"));
            Assert.Equal([0x89, (byte)'P', (byte)'N', (byte)'G'], png[..4]);
        }
        var report = File.ReadAllText(Path.Combine(_out, RenderCommand.ReportFileName));
        Assert.StartsWith("EM020: PASS", report);
    }

    [Fact]
    public void All_white_model_fails()
    {
        var out_ = Path.Combine(_out, "result");

        Assert.Equal(1, RenderCommand.Run(["--skin", WhiteSkin(), "--out", out_]));

        var report = File.ReadAllText(Path.Combine(out_, RenderCommand.ReportFileName));
        Assert.StartsWith("EM020: FAIL", report);
        Assert.Contains("black is below", report);
        Assert.Contains("white is above", report);
        Assert.Contains("orange is below", report);
    }

    [Fact]
    public void Posed_render_differs_from_the_rest_pose()
    {
        var emd = new EmdFile(BioVersion.Biohazard2, PinguEmd);
        var frame = Pose.Find(emd);
        // Animation 0 stands still, so the next one is the first that moves.
        Assert.Equal(new Frame(0, 1, 15), frame);

        var texture = new Texture(PinguTim);
        foreach (var view in new[] { View.Side, View.Front })
        {
            var posed = Renderer.Render(Pose.Apply(emd, frame), texture, view);
            var rest = Renderer.Render(Pose.Apply(emd, null), texture, view);
            Assert.NotEqual(rest.Pixels, posed.Pixels);
        }
    }
}
