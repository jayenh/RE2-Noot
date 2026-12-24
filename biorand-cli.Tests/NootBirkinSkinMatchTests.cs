using NootFit;
using NootInventory;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

/// <summary>The Birkin fallback: each [NOOT] Birkin skin is its unchanged Christmas EMD, with the Christmas TIM layout.</summary>
public sealed class NootBirkinSkinMatchTests
{
    private static string Repository
    {
        get
        {
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
                root = root.Parent!;
            return root.FullName;
        }
    }

    // The same Christmas reference of each Birkin form as NootBirkinRepaintTests. Birkin 3 has no skin.
    [Theory]
    [InlineData("1", "30", "1/em030")]
    [InlineData("2", "31", "2/em031")]
    [InlineData("4", "33", "3/EM033")]
    [InlineData("5", "34", "4/em034")]
    public void Birkin_skin_is_the_Christmas_EMD_with_the_Christmas_TIM_layout(string skin, string id, string reference)
    {
        var folder = $"[NOOT] Pingu Birkin {skin}";
        var noot = Path.Combine(Repository, "Noot Files", "DATAPACKS", "NootEdition", "data", "re2", "emd",
            folder, $"EM0{id}.EMD");
        var xmas = Path.Combine(Repository, Inventory.ReferenceDirectory, $"[XMAS] Mutant Santa {reference}.EMD");

        // EMD check: the skin must be the Christmas mesh, byte for byte.
        var nootEmd = File.ReadAllBytes(noot);
        var xmasEmd = File.ReadAllBytes(xmas);
        Assert.True(nootEmd.AsSpan().SequenceEqual(xmasEmd),
            $"{folder}: EMD check failed, {Path.GetFileName(noot)} is {nootEmd.Length} bytes and is not byte-identical to its Christmas reference {Path.GetFileName(xmas)} ({xmasEmd.Length} bytes).");

        // TIM checks: the same file size and palette count as the Christmas TIM.
        var nootTimPath = Path.ChangeExtension(noot, ".TIM");
        var xmasTimPath = Path.ChangeExtension(xmas, ".TIM");
        var nootTim = File.ReadAllBytes(nootTimPath);
        var xmasTim = File.ReadAllBytes(xmasTimPath);
        Assert.True(nootTim.Length == xmasTim.Length,
            $"{folder}: TIM size check failed, {Path.GetFileName(nootTimPath)} is {nootTim.Length} bytes but its Christmas reference {Path.GetFileName(xmasTimPath)} is {xmasTim.Length} bytes.");

        var nootPalettes = new TimImage(nootTim, nootTimPath).Palettes;
        var xmasPalettes = new TimImage(xmasTim, xmasTimPath).Palettes;
        Assert.True(nootPalettes == xmasPalettes,
            $"{folder}: TIM palette check failed, {Path.GetFileName(nootTimPath)} has {nootPalettes} palettes but its Christmas reference {Path.GetFileName(xmasTimPath)} has {xmasPalettes}.");
    }
}
