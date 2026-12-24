using System.Xml.Linq;
using Xunit;

namespace BioRand.Cli.Tests;

public sealed class MainWindowLayoutTests
{
    private static readonly XNamespace Presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    private static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";

    // The Enemy Skins list can grow past the window height, so its column must
    // give the list a bounded height (Grid row "*") and keep the Noot checkbox
    // in its own row below it. A StackPanel would give the list unlimited height.
    [Fact]
    public void Enemy_skins_column_scrolls_and_keeps_noot_checkbox_visible()
    {
        var root = XDocument.Load(GetMainWindowXamlPath()).Root!;

        var container = root.Descendants()
            .First(x => x.Name.LocalName == "GrowlessContainer" && (string?)x.Attribute("Grid.Column") == "0");

        var containerChildren = container.Elements().ToList();
        Assert.DoesNotContain(containerChildren, x => x.Name.LocalName == "StackPanel");

        var grid = Assert.Single(containerChildren);
        Assert.Equal("Grid", grid.Name.LocalName);

        var rowDefinitions = grid.Elements().Single(x => x.Name.LocalName == "Grid.RowDefinitions")
            .Elements().Select(x => (string?)x.Attribute("Height")).ToList();
        Assert.Equal(new[] { "*", "Auto", "Auto" }, rowDefinitions);

        var enemySkins = FindNamed(grid, "chkEnemySkins");
        Assert.Equal("0", (string?)enemySkins.Attribute("Grid.Row"));

        var noot = FindNamed(grid, "chkNootNootMode");
        Assert.Equal("1", (string?)noot.Attribute("Grid.Row"));

        var bosses = FindNamed(grid, "chkNootNootBosses");
        Assert.Equal("2", (string?)bosses.Attribute("Grid.Row"));
        Assert.Equal("NOOT NOOT BOSSES", (string?)bosses.Attribute("Content"));
    }

    [Fact]
    public void Npc_column_scrolls_and_keeps_xmas_only_checkbox_visible()
    {
        var root = XDocument.Load(GetMainWindowXamlPath()).Root!;

        var container = FindNamed(root, "listNPCs").Ancestors()
            .First(x => x.Name.LocalName == "GrowlessContainer");

        var grid = Assert.Single(container.Elements());
        Assert.Equal("Grid", grid.Name.LocalName);

        var rowDefinitions = grid.Elements().Single(x => x.Name.LocalName == "Grid.RowDefinitions")
            .Elements().Select(x => (string?)x.Attribute("Height")).ToList();
        Assert.Equal(new[] { "*", "Auto" }, rowDefinitions);

        var npcs = FindNamed(grid, "chkRngChars");
        Assert.Equal("0", (string?)npcs.Attribute("Grid.Row"));
        Assert.Equal("listNPCs", (string?)Assert.Single(npcs.Elements()).Attribute(Xaml + "Name"));

        var xmasOnly = FindNamed(grid, "chkNpcXmasOnly");
        Assert.Equal("1", (string?)xmasOnly.Attribute("Grid.Row"));
        Assert.Equal("[XMAS] only", (string?)xmasOnly.Attribute("Content"));
    }

    [Fact]
    public void Xmas_only_random_player_checkbox_sits_under_player_dropdowns()
    {
        var root = XDocument.Load(GetMainWindowXamlPath()).Root!;

        var checkBox = FindNamed(root, "chkXmasOnlyRandomPlayer");
        Assert.Equal("[XMAS] only when Random", (string?)checkBox.Attribute("Content"));

        // It must be in the Change Player Character group, after the Claire dropdown.
        var group = checkBox.Ancestors().First(x => x.Name.LocalName == "CheckGroupBox");
        Assert.Equal("chkPlayer", (string?)group.Attribute(Xaml + "Name"));

        var siblings = checkBox.Parent!.Elements().ToList();
        var claireIndex = siblings.FindIndex(x => (string?)x.Attribute(Xaml + "Name") == "dropdownPlayer1Container");
        Assert.True(claireIndex >= 0);
        Assert.Equal(claireIndex + 1, siblings.IndexOf(checkBox));

        // It is never hidden or disabled by default.
        Assert.Null(checkBox.Attribute("Visibility"));
        Assert.Null(checkBox.Attribute("IsEnabled"));
    }

    private static XElement FindNamed(XElement scope, string name)
    {
        return scope.Descendants()
            .First(x => (string?)x.Attribute(Xaml + "Name") == name);
    }

    private static string GetMainWindowXamlPath()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "biorand.sln")))
                return Path.Combine(directory.FullName, "biorand", "MainWindow.xaml");
        }
        throw new InvalidOperationException("Could not find the repository root (biorand.sln).");
    }
}
