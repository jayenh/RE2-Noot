using System.Buffers.Binary;
using NootRender;
using Xunit;

namespace IntelOrca.Biohazard.BioRand.Cli.Tests;

public sealed class NootEmdCompareTests
{
    private const int Morph = 0, Edd0 = 1, Emr0 = 2, Mesh = 7;

    private static int Offset(byte[] data, int section) => BinaryPrimitives.ReadInt32LittleEndian(
        data.AsSpan(BinaryPrimitives.ReadInt32LittleEndian(data) + section * 4));

    /// <summary>Compares the small EMD of the validator's tests with a changed copy of it.</summary>
    private static IReadOnlyList<Difference> Changed(int section, params (int At, ushort Value)[] patches)
    {
        var data = NootEmdStructureTests.Emd();
        foreach (var (at, value) in patches)
            BinaryPrimitives.WriteUInt16LittleEndian(data.AsSpan(Offset(data, section) + at), value);
        return EmdCompare.Compare(NootEmdStructureTests.Emd(), data);
    }

    [Fact]
    public void Identical_files_have_no_differences() =>
        Assert.Empty(EmdCompare.Compare(NootEmdStructureTests.Emd(), NootEmdStructureTests.Emd()));

    [Fact]
    public void A_mesh_only_difference_is_expected()
    {
        // The number of triangles of the first part.
        var difference = Assert.Single(Changed(Mesh, (32, 0)));

        Assert.Equal(("mesh", 0, "triangles", 1, 0, Verdict.Expected), (difference.Section, difference.Index,
            difference.What, difference.Reference, difference.Skin, difference.Verdict));
    }

    [Fact]
    public void A_bone_count_difference_is_unexpected()
    {
        var difference = Assert.Single(Changed(Emr0, (4, 3)));

        Assert.Equal(("emr0", "bones", Verdict.Unexpected),
            (difference.Section, difference.What, difference.Verdict));
    }

    [Fact]
    public void An_animation_count_difference_is_unexpected()
    {
        // The list of animations ends where the first one's frames start.
        var differences = Changed(Edd0, (2, 8));

        Assert.Contains(differences, x => x is { Section: "edd0", What: "animations", Reference: 1, Skin: 2 });
        Assert.All(differences, x => Assert.Equal(Verdict.Unexpected, x.Verdict));
    }

    [Fact]
    public void A_morph_of_more_vertices_than_the_part_has_is_an_error()
    {
        // Four vertices a set, in one set.
        var differences = Changed(Morph, (16, 24), (20, 0));

        Assert.Equal(1, Assert.Single(differences, x => x.Verdict == Verdict.Error).Index);
        Assert.Contains(differences, x => x is { What: "vertices", Skin: 4, Verdict: Verdict.Unexpected });
    }

    [Fact]
    public void A_morphed_part_that_the_mesh_lacks_is_an_error()
    {
        // Two objects are left, so one part.
        var differences = Changed(Mesh, (8, 2));

        Assert.Contains(differences, x => x is { Section: "mesh", What: "parts", Verdict: Verdict.Unexpected });
        Assert.Contains(differences, x => x is { Section: "morph", Index: 1, Verdict: Verdict.Error });
    }

    [Fact]
    public void A_damaged_skin_is_reported_without_throwing()
    {
        var valid = NootEmdStructureTests.Emd();
        Assert.Contains(EmdCompare.Compare(valid, []), x => x.Verdict == Verdict.Error);
        for (var i = 0; i + 4 <= valid.Length; i += 2)
        {
            var data = valid.ToArray();
            data.AsSpan(i, 4).Fill(0xFF);
            EmdCompare.Compare(valid, data);
            EmdCompare.Compare(valid, valid[..i]);
        }
    }

    [Fact]
    public void A_real_boss_skin_can_be_compared_with_its_reference()
    {
        var bosses = EmdCompare.Bosses(NootEmdStructureTests.Repository());
        var birkin = Assert.Single(bosses, x => x.Id == 0x30);

        Assert.All(bosses, x => Assert.True(File.Exists(x.Skin) && File.Exists(x.Reference), x.Skin));
        Assert.NotNull(EmdCompare.Compare(birkin.Reference, birkin.Skin));
    }
}
