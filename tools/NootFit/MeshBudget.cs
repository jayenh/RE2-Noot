using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;
using NootInventory;
using NootRender;

namespace NootFit;

/// <summary>How much detail Pingu keeps.</summary>
/// <param name="Sides">Segments around the filler ellipsoids.</param>
/// <param name="Rings">Segments along the filler ellipsoids.</param>
/// <param name="Feet">
/// The cell in which the vertices of the feet are merged, as a share of their size, or 0.
/// </param>
/// <param name="Rest">The same for the head, body and wings.</param>
public readonly record struct Detail(int Sides, int Rings, float Feet, float Rest);

/// <summary>Fits Pingu with only as much less detail as it takes to meet a mesh size budget.</summary>
public static class MeshBudget
{
    // Merged further than this, the feet lose their shape.
    private const float MostFeet = 0.12f;

    /// <summary>
    /// The steps of reduction, after full detail. The filler goes first, then the feet, which have
    /// many vertices for their size, and last the head, body and wings (with the feet, past their cap).
    /// </summary>
    public static IEnumerable<Detail> Steps()
    {
        yield return new(8, 5, 0, 0);
        yield return new(6, 4, 0, 0);
        yield return new(4, 3, 0, 0);
        for (var feet = 0.02f; feet < MostFeet; feet *= 1.1f)
            yield return new(4, 3, feet, 0);
        for (var rest = 0.02f; rest < 0.5f; rest *= 1.1f)
            yield return new(4, 3, MathF.Max(MostFeet, rest), rest);
    }

    /// <returns>The first fit within the budget, and its TIM.</returns>
    /// <param name="budget">The most bytes that the mesh section can have.</param>
    /// <param name="skin">The name to give in an error.</param>
    /// <exception cref="FitException">No fit is within the budget and passes the checks.</exception>
    public static (EmdFile, byte[]) Fit(
        PinguModel pingu, string pinguTimPath, string targetPath, TextureLimits limits,
        BoundingSize size, int id, bool quads, int budget, string skin)
    {
        var pinguTim = File.ReadAllBytes(pinguTimPath);
        var smallest = int.MaxValue;
        foreach (var detail in Steps().Cast<Detail?>().Prepend(null))
        {
            var emd = Fitter.ReadEmd(targetPath);
            Fitter.Fit(detail is Detail d ? pingu.Reduced(d) : pingu, emd, size, id, quads, budgeted: true);
            var bytes = emd.Md1.Data.Length;
            if (bytes > budget)
            {
                smallest = Math.Min(smallest, bytes);
                continue;
            }

            var tim = Texture.Convert(pinguTim, pinguTimPath, limits, emd.Md1);
            var failures = Check(emd, tim, new TimImage(pinguTim, pinguTimPath));
            if (failures.Count == 0)
                return (emd, tim);
            throw new FitException(
                $"{skin}: the mesh cannot meet its budget of {budget} bytes. At {bytes} bytes it fails: " +
                $"{string.Join(", ", failures)}.");
        }
        throw new FitException(
            $"{skin}: the mesh is {smallest} bytes at its least detail, over its budget of {budget} bytes.");
    }

    /// <summary>The reasons that a fit fails the UV coverage or likeness check.</summary>
    private static List<string> Check(EmdFile emd, byte[] tim, TimImage pingu)
    {
        var directory = Directory.CreateTempSubdirectory("nootbudget").FullName;
        try
        {
            var emdPath = Path.Combine(directory, "model.EMD");
            var timPath = Path.Combine(directory, "model.TIM");
            emd.Save(emdPath);
            File.WriteAllBytes(timPath, tim);

            var failures = new List<string>();
            if (!UvCoverage.Read(emdPath, timPath, pingu).Passed)
                failures.Add("UV coverage");
            var saved = Fitter.ReadEmd(emdPath);
            var shape = Pose.Apply(saved, Pose.Find(saved));
            var texture = new NootRender.Texture(timPath);
            var score = Score.Of(
                Renderer.Render(shape, texture, View.Side), Renderer.Render(shape, texture, View.Front));
            failures.AddRange(score.Failures().Select(x => $"likeness ({x})"));
            return failures;
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}
