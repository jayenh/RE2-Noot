using NootInventory;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public class NootInventoryTests
{
    // 0 -> 1 -> 2
    private static Skeleton Chain() => Skeleton.FromChildren([[1], [2], []]);
    // 0 -> 1, 2
    private static Skeleton Fork() => Skeleton.FromChildren([[1, 2], [], []]);

    [Fact]
    public void Hierarchy_is_recorded_as_parents()
    {
        Assert.Equal([-1, 0, 1], Chain().Parents);
        Assert.Equal([-1, 0, 0], Fork().Parents);
    }

    [Fact]
    public void Skeletons_compare_by_bone_count_and_hierarchy()
    {
        Assert.Equal(Chain(), Chain());
        Assert.Equal(Chain().GetHashCode(), Chain().GetHashCode());
        Assert.Equal(Fork(), Skeleton.FromChildren([[2, 1], [], []]));
        Assert.NotEqual(Chain(), Fork());
        Assert.NotEqual(Chain(), Skeleton.FromChildren([[1], []]));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(5, -1)]
    public void Invalid_children_are_rejected(int first, int second)
    {
        var children = second < 0 ? new int[][] { [first], [] } : [[first], [], [second]];
        Assert.Throws<InvalidDataException>(() => Skeleton.FromChildren(children));
    }

    [Fact]
    public void Identical_skeletons_share_a_group()
    {
        var groups = Skeleton.Group([(0x22, Fork()), (0x20, Chain()), (0x24, Fork()), (0x21, Chain())]);

        Assert.Equal(["G01", "G02"], groups.Select(x => x.Name));
        Assert.Equal([0x20, 0x21], groups[0].Ids);
        Assert.Equal([0x22, 0x24], groups[1].Ids);
        Assert.Equal(Fork(), groups[1].Skeleton);
    }

    [Fact]
    public void Committed_report_is_up_to_date()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "biorand.sln")))
            root = root.Parent!;
        var inventory = Inventory.Create(root.FullName);

        string Committed(string name) =>
            File.ReadAllText(Path.Combine(root.FullName, "docs", "noot", name)).ReplaceLineEndings("\n");
        Assert.Equal(Committed(Report.JsonFileName), Report.ToJson(inventory));
        Assert.Equal(Committed(Report.MarkdownFileName), Report.ToMarkdown(inventory));
    }
}
