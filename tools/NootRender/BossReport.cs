using System.Text;
using System.Text.RegularExpressions;

namespace NootRender;

/// <summary>What the checks found in one boss skin folder.</summary>
/// <param name="Name">The folder's name without <c>[NOOT] Pingu </c>.</param>
/// <param name="Missing">There is no folder, and none is expected, so nothing was checked.</param>
/// <param name="Problems">Errors and warnings of the structure and TIM checks.</param>
/// <param name="Differences">From the reference EMD.</param>
public sealed record BossResult(
    string Name, bool Missing, IReadOnlyList<BossProblem> Problems, IReadOnlyList<Difference> Differences)
{
    public bool Failed => Problems.Any(x => x.IsError) || Differences.Any(x => x.Verdict == Verdict.Error);
}

public sealed record BossProblem(bool IsError, string Message);

/// <summary>
/// Runs the EMD structure check, the TIM check and the reference comparison on every boss skin.
/// </summary>
public static partial class BossReport
{
    // It has no reference model, so no skin; see docs/noot/known-gaps.md.
    private const string KnownGap = "Birkin 3";

    /// <summary>
    /// Writes the report to the console, and as Markdown to <paramref name="outFile"/> if given.
    /// Returns 1 if any skin has an error, and otherwise 0.
    /// </summary>
    public static int Run(string repository, string? outFile, TextWriter console)
    {
        var results = Check(repository);
        console.Write(Text(results));
        if (outFile != null)
            File.WriteAllText(outFile, Markdown(results));
        return results.Any(x => x.Failed) ? 1 : 0;
    }

    /// <summary>Every boss skin, in the order that they are reported.</summary>
    public static IReadOnlyList<BossResult> Check(string repository)
    {
        // The build script says where the skins are, and which EMD each was fitted to.
        var bosses = EmdCompare.Bosses(repository);
        if (bosses.Count == 0)
            throw new InvalidDataException("No boss skins were found in tools/noot/build-bosses.sh.");

        var root = Path.GetDirectoryName(Path.GetDirectoryName(bosses[0].Skin))!;
        // A skin that the script builds is checked even if its folder is gone, so that it fails.
        var folders = Directory.GetDirectories(root)
            .Union(bosses.Select(x => Path.GetDirectoryName(x.Skin)!))
            .Where(x => BossFolder().IsMatch(Path.GetFileName(x)))
            .ToArray();

        var results = folders.Select(x => CheckSkin(x, bosses)).ToList();
        if (results.All(x => x.Name != KnownGap))
            results.Add(new(KnownGap, true, [], []));

        return results
            .OrderBy(x => x.Name.StartsWith("Birkin", StringComparison.Ordinal) ? 0 : x.Name[0] == 'G' ? 1 : 2)
            .ThenBy(x => x.Failed ? 0 : x.Missing ? 2 : 1)
            .ThenBy(x => x.Name, StringComparer.Ordinal)
            .ToArray();
    }

    private static BossResult CheckSkin(string folder, IReadOnlyList<BossReference> bosses)
    {
        var problems = new List<BossProblem>();
        var differences = new List<Difference>();
        var name = Path.GetFileName(folder)["[NOOT] Pingu ".Length..];

        var models = Directory.Exists(folder)
            ? Directory.GetFiles(folder)
                .Where(x => Path.GetExtension(x).Equals(".emd", StringComparison.OrdinalIgnoreCase))
                .Order(StringComparer.OrdinalIgnoreCase)
                .ToList()
            : [];
        // The EMD that the script builds is expected, whatever else is there.
        foreach (var boss in bosses.Where(x => Path.GetDirectoryName(x.Skin) == folder))
        {
            if (!models.Any(x => Path.GetFileName(x).Equals(Path.GetFileName(boss.Skin), StringComparison.OrdinalIgnoreCase)))
                problems.Add(new(true, $"{Path.GetFileName(boss.Skin)}: the file is missing."));
        }
        if (models.Count == 0 && problems.Count == 0)
            problems.Add(new(true, "There are no EMD files."));

        foreach (var model in models)
        {
            var file = Path.GetFileName(model);
            void Add(bool isError, string message, string? about = null) =>
                problems.Add(new(isError, $"{about ?? file}: {message}"));

            var reference = bosses.FirstOrDefault(x => x.Skin.Equals(model, StringComparison.OrdinalIgnoreCase))?.Reference;
            if (reference == null)
                Add(false, "There is no reference EMD, so it was not compared.");
            else if (!File.Exists(reference))
            {
                Add(true, $"The reference EMD {Path.GetFileName(reference)} is missing.");
                reference = null;
            }

            foreach (var finding in EmdStructure.Validate(model))
            {
                var part = finding.Part == null ? "" : $" part {finding.Part}";
                Add(finding.Severity == Severity.Error, $"{finding.Check} ({finding.Section}{part}): {finding.Message}");
            }

            var timName = Path.ChangeExtension(file, ".TIM");
            if (FindFile(folder, timName) is { } tim)
            {
                var referenceTim = reference == null
                    ? null
                    : FindFile(Path.GetDirectoryName(reference)!, Path.ChangeExtension(Path.GetFileName(reference), ".TIM"));
                if (reference != null && referenceTim == null)
                    Add(false, "The reference has no TIM, so the TIM was not compared.");
                foreach (var finding in TimCheck.Run(File.ReadAllBytes(tim), referenceTim == null ? null : File.ReadAllBytes(referenceTim)))
                    Add(finding.Severity == TimSeverity.Error, $"{finding.Check}: {finding.Message}", timName);
            }
            else
                Add(true, "The file is missing.", timName);

            if (reference != null)
                differences.AddRange(EmdCompare.Compare(reference, model));
        }
        return new(name, false, problems, differences);
    }

    private static string? FindFile(string folder, string name) =>
        Directory.GetFiles(folder).FirstOrDefault(x => Path.GetFileName(x).Equals(name, StringComparison.OrdinalIgnoreCase));

    private static string Status(BossResult result) => result.Missing ? "NO SKIN" : result.Failed ? "FAIL" : "PASS";

    private static string Summary(IReadOnlyList<BossResult> results) =>
        $"{results.Count(x => !x.Missing && !x.Failed)} passed, {results.Count(x => x.Failed)} failed, " +
        $"{results.Count(x => x.Missing)} with no skin.";

    private static string Text(IReadOnlyList<BossResult> results)
    {
        var text = new StringBuilder();
        foreach (var result in results)
        {
            text.AppendLine($"{result.Name}: {Status(result)}");
            if (result.Missing)
                continue;

            foreach (var problem in result.Problems)
                text.AppendLine($"  {(problem.IsError ? "error" : "warning")}: {problem.Message}");
            text.AppendLine(result.Differences.Count == 0 ? "  Reference comparison: no differences listed." : "  Reference comparison:");
            foreach (var difference in result.Differences)
            {
                var mark = difference.Verdict switch
                {
                    Verdict.Error => "!! ERROR ",
                    Verdict.Unexpected => "!! UNEXPECTED ",
                    _ => "expected "
                };
                text.AppendLine($"    {mark}{difference.Message}");
            }
        }
        text.AppendLine(Summary(results));
        return text.ToString();
    }

    private static string Markdown(IReadOnlyList<BossResult> results)
    {
        var text = new StringBuilder();
        void Line(string line = "") => text.Append(line).Append('\n');

        Line("# Boss EMD and TIM validation report");
        Line();
        Line("Made by `NootRender --validate-bosses`; see [the validator](boss-emd-validator.md).");
        Line();
        Line(Summary(results));
        Line();
        if (!results.Any(x => x.Failed))
        {
            Line("**No error points at a fitter bug.** The structural EMD and TIM problems that these checks look " +
                "for are ruled out as the cause of the graphics freeze; see [the boss fitter](boss-fitter.md#validator-findings).");
            Line();
        }
        Line("| Skin | Result | Errors | Warnings | Unexpected differences |");
        Line("|---|---|---|---|---|");
        foreach (var x in results)
        {
            var errors = x.Problems.Count(p => p.IsError) + x.Differences.Count(d => d.Verdict == Verdict.Error);
            Line($"| {x.Name} | {Status(x)} | {errors} | {x.Problems.Count(p => !p.IsError)} | " +
                $"{x.Differences.Count(d => d.Verdict == Verdict.Unexpected)} |");
        }

        foreach (var result in results)
        {
            Line();
            Line($"## {result.Name}: {Status(result)}");
            Line();
            if (result.Missing)
            {
                Line("There is no skin folder, so nothing was checked; see [known gaps](known-gaps.md).");
                continue;
            }

            if (result.Problems.Count == 0)
                Line("No errors or warnings from the structure and TIM checks.");
            foreach (var problem in result.Problems)
                Line($"- {(problem.IsError ? "**Error:**" : "Warning:")} {problem.Message}");

            Line();
            Line("### Reference comparison");
            Line();
            if (result.Differences.Count == 0)
                Line("No differences listed.");
            foreach (var difference in result.Differences)
            {
                Line(difference.Verdict switch
                {
                    Verdict.Error => $"- **ERROR: {difference.Message}**",
                    Verdict.Unexpected => $"- **UNEXPECTED: {difference.Message}**",
                    _ => $"- {difference.Message}"
                });
            }
        }
        return text.ToString();
    }

    [GeneratedRegex(@"^\[NOOT\] Pingu (Birkin|G5?|Tyrant)\b")]
    private static partial Regex BossFolder();
}
