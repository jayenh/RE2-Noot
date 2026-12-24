using IntelOrca.Biohazard.Model;
using NootFit;

namespace NootRender;

public sealed record Result(Frame? Frame, Image Side, Image Front, Score Score);

public static class RenderCommand
{
    private const string Usage =
        "Usage: NootRender --skin <skin folder> --out <directory> [--morph <part>]\n" +
        "       NootRender --coverage <skin folder> [--pingu-tim <TIM>]\n" +
        "       NootRender --coverage-bosses <emd directory> [--pingu-tim <TIM>]\n" +
        "       NootRender --validate-bosses [--out <file>]\n" +
        "       NootRender --birkin-repaint [--out <directory>]";
    public const string ReportFileName = "report.txt";

    public static int Run(string[] args)
    {
        if (args.Length > 0 && args[0] == "--validate-bosses")
            return RunValidation(args);
        if (args.Length > 0 && args[0] == "--birkin-repaint")
            return RunBirkinRepaint(args);
        var options = new Dictionary<string, string>();
        for (var i = 0; i + 1 < args.Length; i += 2)
            options[args[i]] = args[i + 1];
        if (args.Length > 0 && args[0] is "--coverage" or "--coverage-bosses")
            return RunCoverage(args, options);
        int? morph = options.TryGetValue("--morph", out var value) && int.TryParse(value, out var part) ? part : null;
        if (args.Length != (morph == null ? 4 : 6) || !options.TryGetValue("--skin", out var skin) || !options.TryGetValue("--out", out var outDir))
        {
            Console.Error.WriteLine(Usage);
            return 1;
        }

        try
        {
            return Run(skin, outDir, morph) ? 0 : 1;
        }
        catch (Exception ex) when (ex is FitException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static int RunValidation(string[] args)
    {
        if (args is not ([_] or [_, "--out", _]))
        {
            Console.Error.WriteLine(Usage);
            return 1;
        }

        try
        {
            return BossReport.Run(FindRepository(), args.Length == 3 ? args[2] : null, Console.Out);
        }
        catch (Exception ex) when (ex is FitException or IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static int RunBirkinRepaint(string[] args)
    {
        if (args is not ([_] or [_, "--out", _]))
        {
            Console.Error.WriteLine(Usage);
            return 1;
        }

        try
        {
            var repository = FindRepository();
            BirkinRepaint.Run(repository, args.Length == 3 ? args[2] : Path.Combine(repository, BirkinRepaint.ImageDirectory));
            return 0;
        }
        catch (Exception ex) when (ex is FitException or IOException or UnauthorizedAccessException or InvalidDataException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    /// <summary>The repository that holds the current directory.</summary>
    private static string FindRepository()
    {
        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir != null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "tools", "noot", "build-bosses.sh")))
                return dir.FullName;
        }
        throw new FitException("The boss build script was not found. Run from inside the repository.");
    }

    private static int RunCoverage(string[] args, Dictionary<string, string> options)
    {
        var hasTim = options.TryGetValue("--pingu-tim", out var pinguTim);
        if (args.Length != (hasTim ? 4 : 2))
        {
            Console.Error.WriteLine(Usage);
            return 1;
        }

        try
        {
            pinguTim ??= FindPinguTim();
            var passed = args[0] == "--coverage"
                ? UvCoverage.RunSkin(args[1], pinguTim, Console.Out)
                : UvCoverage.RunBosses(args[1], pinguTim, Console.Out);
            return passed ? 0 : 1;
        }
        catch (Exception ex) when (ex is FitException or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    /// <summary>The Pingu dog's TIM in the repository that holds the current directory.</summary>
    private static string FindPinguTim()
    {
        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir != null; dir = dir.Parent)
        {
            var path = Path.Combine(dir.FullName, "Christmas Files", "DATAPACKS", "XmasEdition",
                "data", "re2", "emd", "[XMAS] Pingu", "EM020.TIM");
            if (File.Exists(path))
                return path;
        }
        throw new FitException("The Pingu TIM was not found. Run from inside the repository or give --pingu-tim.");
    }

    /// <summary>Renders a model in its posed frame and scores both views together.</summary>
    public static Result Render(string emdPath, string timPath)
    {
        var emd = Fitter.ReadEmd(emdPath);
        var frame = Pose.Find(emd);
        return Render(emd, timPath, frame, Pose.Apply(emd, frame));
    }

    /// <summary>
    /// Renders a model part way through its morph: with the given part in place of the body, in
    /// one of the morph sets. Later sets are shown later in the animation.
    /// </summary>
    public static Result RenderMorph(string emdPath, string timPath, int part, int set)
    {
        var emd = Fitter.ReadEmd(emdPath);
        var morph = new Morph(emd);
        var frame = Pose.Find(emd) ?? throw new FitException("The model has no animation.");
        var length = ((Edd1)emd.GetEdd(frame.Set)).GetFrames(frame.Animation).ToArray().Length;
        frame = frame with { Time = (length - 1) * set / (morph.Count - 1) };
        var offsets = morph.Apply(emd, part, set);
        return Render(emd, timPath, frame, Pose.Apply(emd, frame, offsets));
    }

    private static Result Render(EmdFile emd, string timPath, Frame? frame, Shape shape)
    {
        var texture = new Texture(timPath);
        var side = Renderer.Render(shape, texture, View.Side);
        var front = Renderer.Render(shape, texture, View.Front);
        return new Result(frame, side, front, Score.Of(side, front));
    }

    /// <summary>Renders and scores every model in a skin folder. True if all of them pass.</summary>
    private static bool Run(string skin, string outDir, int? morph)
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
                var texturePath = tim ?? throw new FitException($"There is no {name}.TIM.");
                void Add(string label, Result result)
                {
                    Png.Save(result.Side, Path.Combine(outDir, label + "-side.png"));
                    Png.Save(result.Front, Path.Combine(outDir, label + "-front.png"));
                    var failures = result.Score.Failures();
                    passed &= failures.Count == 0;
                    report.Add(Describe(label, result, failures));
                }

                Add(name, Render(model, texturePath));
                if (morph is int part)
                {
                    var sets = new Morph(Fitter.ReadEmd(model)).Count;
                    for (var set = 0; set < sets; set++)
                        Add($"{name}-morph{set}", RenderMorph(model, texturePath, part, set));
                }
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
