using IntelOrca.Biohazard.Model;
using NootFit;

namespace NootRender;

public sealed record Result(Frame? Frame, Image Side, Image Front, Score Score);

public static class RenderCommand
{
    private const string Usage = "Usage: NootRender --skin <skin folder> --out <directory>";
    public const string ReportFileName = "report.txt";

    public static int Run(string[] args)
    {
        var options = new Dictionary<string, string>();
        for (var i = 0; i + 1 < args.Length; i += 2)
            options[args[i]] = args[i + 1];
        if (args.Length != 4 || !options.TryGetValue("--skin", out var skin) || !options.TryGetValue("--out", out var outDir))
        {
            Console.Error.WriteLine(Usage);
            return 1;
        }

        try
        {
            return Run(skin, outDir) ? 0 : 1;
        }
        catch (Exception ex) when (ex is FitException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    /// <summary>Renders a model in its posed frame and scores both views together.</summary>
    public static Result Render(string emdPath, string timPath)
    {
        var emd = Fitter.ReadEmd(emdPath);
        var frame = Pose.Find(emd);
        var shape = Pose.Apply(emd, frame);
        var texture = new Texture(timPath);
        var side = Renderer.Render(shape, texture, View.Side);
        var front = Renderer.Render(shape, texture, View.Front);
        return new Result(frame, side, front, Score.Of(side, front));
    }

    /// <summary>Renders and scores every model in a skin folder. True if all of them pass.</summary>
    private static bool Run(string skin, string outDir)
    {
        var files = Directory.GetFiles(skin).Order(StringComparer.OrdinalIgnoreCase).ToArray();
        var models = files.Where(x => Path.GetExtension(x).Equals(".emd", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (models.Length == 0)
            throw new FitException($"There are no EMD files in {skin}.");

        Directory.CreateDirectory(outDir);
        var report = new List<string>();
        var passed = true;
        foreach (var model in models)
        {
            var name = Path.GetFileNameWithoutExtension(model);
            var tim = files.FirstOrDefault(x => Path.GetFileName(x).Equals(name + ".tim", StringComparison.OrdinalIgnoreCase));
            // A model that cannot be read fails, but the others are still checked.
            try
            {
                var result = Render(model, tim ?? throw new FitException($"There is no {name}.TIM."));
                Png.Save(result.Side, Path.Combine(outDir, name + "-side.png"));
                Png.Save(result.Front, Path.Combine(outDir, name + "-front.png"));
                var failures = result.Score.Failures();
                passed &= failures.Count == 0;
                report.Add(Describe(name, result, failures));
            }
            catch (Exception ex)
            {
                passed = false;
                report.Add($"{name}: FAIL, could not be rendered: {ex.Message}");
            }
        }

        File.WriteAllLines(Path.Combine(outDir, ReportFileName), report);
        report.ForEach(Console.WriteLine);
        return passed;
    }

    private static string Describe(string name, Result result, IReadOnlyList<string> failures)
    {
        var verdict = failures.Count == 0 ? "PASS" : "FAIL, " + string.Join(", ", failures);
        var pose = result.Frame is Frame f ? $"set {f.Set} animation {f.Animation} frame {f.Time}" : "rest";
        var score = result.Score;
        return FormattableString.Invariant(
            $"{name}: {verdict} (black {score.Black:P1}, white {score.White:P1}, orange {score.Orange:P1}; height/width side {HeightToWidth(result.Side):F2}, front {HeightToWidth(result.Front):F2}; pose {pose})");
    }

    /// <summary>Of the box around the silhouette.</summary>
    public static double HeightToWidth(Image image)
    {
        var covered = Enumerable.Range(0, image.Pixels.Length).Where(i => image.Pixels[i] != 0).ToArray();
        if (covered.Length == 0)
            return 0;
        var width = covered.Max(i => i % image.Width) - covered.Min(i => i % image.Width) + 1;
        var height = covered[^1] / image.Width - covered[0] / image.Width + 1;
        return (double)height / width;
    }
}
