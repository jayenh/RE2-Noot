using System;
using System.IO;
using System.Linq;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootBirkinRepaintRenderTests : IDisposable
{
    private readonly string _out = Directory.CreateTempSubdirectory("noot-birkin-renders").FullName;

    public void Dispose() => Directory.Delete(_out, true);

    [Fact]
    public void RegeneratesEveryImageOnThePage()
    {
        Assert.Equal(0, RenderCommand.Run(["--birkin-repaint", "--out", _out]));

        var names = new[] { 1, 2, 4, 5 }
            .SelectMany(n => new[] { "pingu-front", "pingu-side", "xmas-front" }.Select(x => $"birkin{n}-{x}.png"))
            .Order()
            .ToArray();
        Assert.Equal(names, Directory.GetFiles(_out).Select(Path.GetFileName).Order());

        var docs = Path.Combine(FindRepository(), "docs", "noot");
        var page = File.ReadAllText(Path.Combine(docs, "birkin-repaint-renders.md"));
        foreach (var name in names)
        {
            var committed = new FileInfo(Path.Combine(docs, "images", "birkin-repaint", name));
            Assert.True(committed.Exists, name);
            Assert.InRange(committed.Length, 1, 300_000 - 1);
            Assert.InRange(new FileInfo(Path.Combine(_out, name)).Length, 1, 300_000 - 1);
            Assert.Contains($"images/birkin-repaint/{name}", page);
        }

        foreach (var n in new[] { 1, 2, 4, 5 })
        {
            Assert.NotEqual(
                File.ReadAllBytes(Path.Combine(_out, $"birkin{n}-pingu-front.png")),
                File.ReadAllBytes(Path.Combine(_out, $"birkin{n}-xmas-front.png")));
        }
    }

    private static string FindRepository()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(dir!.FullName, "biorand.sln")))
            dir = dir.Parent;
        return dir.FullName;
    }
}
