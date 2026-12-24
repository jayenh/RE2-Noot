using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public class NootBirkinRepaintTests
{
    [Theory]
    [InlineData("1", "30", "1/em030")]
    [InlineData("2", "31", "2/em031")]
    [InlineData("4", "33", "3/EM033")]
    [InlineData("5", "34", "4/em034")]
    public void Repainted_Birkin_TIM_passes_the_TIM_check(string skin, string id, string reference)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        var tim = Path.Combine(AppContext.BaseDirectory, "datapacks", "NootEdition", "re2", "emd",
            $"[NOOT] Pingu Birkin {skin}", $"EM0{id}.TIM");
        var xmas = Path.Combine(root.FullName, "Christmas Files", "DATAPACKS", "XmasEdition", "data", "re2", "emd",
            $"[XMAS] Mutant Santa {reference}.TIM");

        Assert.Empty(TimCheck.Run(File.ReadAllBytes(tim), File.ReadAllBytes(xmas)));
    }
}
