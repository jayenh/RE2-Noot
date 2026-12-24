using System.Buffers.Binary;
using System.Globalization;
using System.Text.RegularExpressions;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

/// <summary>Every [NOOT] skin must still look like the Pingu dog. See docs/noot/likeness-gate.md.</summary>
public class NootLikenessGateTests
{
    private static readonly Regex EmdName = new("^EM(0[0-9A-F]{2})$", RegexOptions.IgnoreCase);

    [Fact]
    public void Every_noot_skin_passes_the_posed_likeness_check()
    {
        var failures = Check(RepoPath("Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd"), KnownGaps());

        Assert.True(failures.Count == 0,
            $"{failures.Count} [NOOT] model(s) fail the likeness check:\n{string.Join("\n", failures)}");
    }

    [Fact]
    public void White_tim_fails_and_every_failing_skin_is_reported()
    {
        var root = Directory.CreateTempSubdirectory("nootgate").FullName;
        try
        {
            CopyWithWhiteTim(root, "[NOOT] Pingu Tyrant 1", "EM02A");
            CopyWithWhiteTim(root, "[NOOT] Pingu G Adult", "EM028");

            var failures = Check(root, KnownGaps());

            Assert.Equal(2, failures.Count);
            Assert.StartsWith("[NOOT] Pingu G Adult EM028 (0x28): ", failures[0]);
            Assert.StartsWith("[NOOT] Pingu Tyrant 1 EM02A (0x2A): ", failures[1]);
            Assert.All(failures, x => Assert.Contains("white is above", x));
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    [Fact]
    public void Known_gap_ids_are_skipped()
    {
        var root = Directory.CreateTempSubdirectory("nootgate").FullName;
        try
        {
            // Baby spider has no reference model, so this file is never read.
            var skin = Directory.CreateDirectory(Path.Combine(root, "[NOOT] Gap")).FullName;
            File.WriteAllBytes(Path.Combine(skin, "EM026.EMD"), []);

            Assert.Empty(Check(root, KnownGaps()));
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    /// <summary>Scores every EM0xx model in each [NOOT] folder. Returns one line per failing model.</summary>
    private static List<string> Check(string emdDirectory, IReadOnlySet<int> gaps)
    {
        var failures = new List<string>();
        var skins = Directory.GetDirectories(emdDirectory)
            .Where(x => Path.GetFileName(x).StartsWith("[NOOT]", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal);
        foreach (var skin in skins)
        {
            foreach (var emdPath in Directory.GetFiles(skin).Order(StringComparer.Ordinal))
            {
                var name = Path.GetFileNameWithoutExtension(emdPath);
                var match = EmdName.Match(name);
                if (!match.Success || !Path.GetExtension(emdPath).Equals(".EMD", StringComparison.OrdinalIgnoreCase))
                    continue;

                var id = int.Parse(match.Groups[1].Value, NumberStyles.HexNumber);
                if (gaps.Contains(id))
                    continue;
                // The Birkin uses the Christmas mesh.
                if (id is 0x30 or 0x31 or 0x33 or 0x34)
                    continue;

                var label = $"{Path.GetFileName(skin)} {name} (0x{id:X2})";
                var timPath = Path.ChangeExtension(emdPath, ".TIM");
                if (!File.Exists(timPath))
                {
                    failures.Add($"{label}: there is no TIM");
                    continue;
                }

                // A model that cannot be rendered fails, and the others are still checked.
                try
                {
                    var reasons = RenderCommand.Render(emdPath, timPath).Score.Failures();
                    if (reasons.Count > 0)
                        failures.Add($"{label}: {string.Join(", ", reasons)}");
                }
                catch (Exception ex)
                {
                    failures.Add($"{label}: could not be rendered: {ex.Message}");
                }
            }
        }
        return failures;
    }

    /// <summary>Copies a repository skin model into a temporary folder, with every palette entry white.</summary>
    private static void CopyWithWhiteTim(string root, string skinName, string model)
    {
        var source = Path.Combine(RepoPath("Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd"), skinName);
        var skin = Directory.CreateDirectory(Path.Combine(root, skinName)).FullName;
        File.Copy(Path.Combine(source, model + ".EMD"), Path.Combine(skin, model + ".EMD"));

        // As in NootRenderTests: the TIM header gives the palette width and height at offsets 16 and 18.
        var tim = File.ReadAllBytes(Path.Combine(source, model + ".TIM"));
        var colours = BinaryPrimitives.ReadUInt16LittleEndian(tim.AsSpan(16)) *
            BinaryPrimitives.ReadUInt16LittleEndian(tim.AsSpan(18));
        for (var i = 0; i < colours; i++)
            BinaryPrimitives.WriteUInt16LittleEndian(tim.AsSpan(20 + i * 2), 0x7FFF);
        File.WriteAllBytes(Path.Combine(skin, model + ".TIM"), tim);
    }

    /// <summary>The IDs in tools/noot/known-gaps.txt, which every [NOOT] gate test skips.</summary>
    internal static IReadOnlySet<int> KnownGaps() =>
        new HashSet<int>(File.ReadAllLines(RepoPath("tools", "noot", "known-gaps.txt"))
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => int.Parse(x.Trim()[2..], NumberStyles.HexNumber)));

    private static string RepoPath(params string[] parts)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        return Path.Combine([root.FullName, .. parts]);
    }
}
