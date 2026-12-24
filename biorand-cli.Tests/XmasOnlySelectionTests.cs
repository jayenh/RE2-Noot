using IntelOrca.Biohazard.BioRand;
using Xunit;

namespace BioRand.Cli.Tests;

public sealed class XmasOnlySelectionTests
{
    private static Dictionary<string, bool> Ticks() => new()
    {
        ["Ada"] = true,
        ["Kendo"] = false,
        ["[XMAS] Santa"] = false,
        ["[XMAS] Nathan [Snowman]"] = true,
        ["[xmas] Lower"] = true,
        ["Elf [XMAS]"] = true
    };

    [Fact]
    public void Select_ticks_only_xmas_names()
    {
        var result = new XmasOnlySelection().Select(Ticks());

        Assert.Equal(
            new[] { "[XMAS] Nathan [Snowman]", "[XMAS] Santa" },
            result.Where(x => x.Value).Select(x => x.Key).Order(StringComparer.Ordinal));
        Assert.Equal(Ticks().Count, result.Count);
    }

    [Fact]
    public void Restore_brings_back_original_ticks()
    {
        var selection = new XmasOnlySelection();

        var result = selection.Restore(selection.Select(Ticks()));

        Assert.Equal(Ticks(), result);
    }

    [Fact]
    public void Restore_overrides_manual_changes_but_leaves_unknown_names()
    {
        var selection = new XmasOnlySelection();
        var changed = selection.Select(Ticks());
        changed["Kendo"] = true;
        changed["[XMAS] Santa"] = true;
        changed["New"] = true;

        var result = selection.Restore(changed);

        var expected = Ticks();
        expected["New"] = true;
        Assert.Equal(expected, result);
    }

    [Fact]
    public void List_without_xmas_names_unticks_all_and_restores()
    {
        var selection = new XmasOnlySelection();
        var ticks = new Dictionary<string, bool> { ["Ada"] = true, ["Kendo"] = false };

        var selected = selection.Select(ticks);

        Assert.All(selected.Values, x => Assert.False(x));
        Assert.Equal(ticks, selection.Restore(selected));
    }

    [Fact]
    public void Restore_does_nothing_after_clear()
    {
        var selection = new XmasOnlySelection();
        var selected = selection.Select(Ticks());

        selection.Clear();

        Assert.Equal(selected, selection.Restore(selected));
    }
}
