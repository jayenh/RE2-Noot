using System.Text.RegularExpressions;
using IntelOrca.Biohazard.Model;
using NootFit;

namespace NootRender;

/// <summary>The polygons of one mesh part that sample outside the Pingu region, by index.</summary>
/// <param name="SwapIn">The part is a spare beyond the last bone, which the game swaps in.</param>
public sealed record OutsidePart(int Part, bool SwapIn, IReadOnlyList<int> Triangles, IReadOnlyList<int> Quads);

/// <summary>A page of the TIM, drawn with one palette, that holds pixels which are not Pingu's.</summary>
public sealed record OtherPixels(int Page, int Palette, int Pixels);

public sealed record ModelCoverage(int Polygons, IReadOnlyList<OutsidePart> Outside, IReadOnlyList<OtherPixels> Other)
{
    public int OutsidePolygons => Outside.Sum(x => x.Triangles.Count + x.Quads.Count);
    public bool Passed => Outside.Count == 0 && Other.Count == 0;
}

/// <summary>
/// Checks that a skin can only show Pingu's texture: the left half of the Pingu dog's TIM, which
/// is its first page, drawn with its first palette.
/// </summary>
public static class UvCoverage
{
    // Tyrant 1 to 3, the G forms (G Adult, G5 and so on) and Birkin.
    private static readonly Regex s_bossFolder = new(@"^\[NOOT\] Pingu (Tyrant|Birkin|G\d*\b)");

    /// <param name="pingu">The Pingu dog's TIM, which says what Pingu's pixels are.</param>
    public static ModelCoverage Read(string emdPath, string timPath, TimImage pingu)
    {
        var emd = Fitter.ReadEmd(emdPath);
        var tim = new TimImage(File.ReadAllBytes(timPath), timPath);
        var bones = Enumerable.Range(0, 3)
            .Select(emd.GetEmr)
            .FirstOrDefault(x => x.Data.Length >= 8 && x.NumArmatures > 0)?.NumParts
            ?? throw new FitException("The model has no skeleton.");

        // The region is a rectangle, so a polygon is inside it if all of its corners are.
        bool Outside(int clut, int page, params int[] uv) =>
            NootFit.Texture.PageOf(page) != 0 || NootFit.Texture.PaletteOf(clut) != 0 ||
            uv.Where((value, i) => value >= (i % 2 == 0 ? TextureLimits.PageWidth : tim.Height)).Any();

        var polygons = 0;
        var outside = new List<OutsidePart>();
        var parts = emd.Md1.ToBuilder().Parts;
        for (var i = 0; i < parts.Count; i++)
        {
            polygons += parts[i].TriangleTextures.Count + parts[i].QuadTextures.Count;
            var triangles = parts[i].TriangleTextures
                .Select((t, n) => (n, bad: Outside(t.clutId, t.page, t.u0, t.v0, t.u1, t.v1, t.u2, t.v2)))
                .Where(x => x.bad).Select(x => x.n).ToArray();
            var quads = parts[i].QuadTextures
                .Select((t, n) => (n, bad: Outside(t.clutId, t.page, t.u0, t.v0, t.u1, t.v1, t.u2, t.v2, t.u3, t.v3)))
                .Where(x => x.bad).Select(x => x.n).ToArray();
            if (triangles.Length != 0 || quads.Length != 0)
                outside.Add(new OutsidePart(i, i >= bones, triangles, quads));
        }

        return new ModelCoverage(polygons, outside, ReadOtherPixels(tim, pingu));
    }

    // Every page and palette is checked, not only those the mesh names, as the game may pick its own.
    private static List<OtherPixels> ReadOtherPixels(TimImage tim, TimImage pingu)
    {
        var result = new List<OtherPixels>();
        var pages = (tim.Width + tim.PageWidth - 1) / tim.PageWidth;
        for (var page = 0; page < pages; page++)
        {
            for (var palette = 0; palette < tim.Palettes; palette++)
            {
                var count = 0;
                for (var x = page * tim.PageWidth; x < Math.Min(tim.Width, (page + 1) * tim.PageWidth); x++)
                {
                    var u = x % tim.PageWidth;
                    for (var v = 0; v < tim.Height; v++)
                    {
                        if (u >= TextureLimits.PageWidth || v >= pingu.Height ||
                            tim.ColourAt(x, v, palette) != pingu.ColourAt(u, v, 0))
                            count++;
                    }
                }
                if (count != 0)
                    result.Add(new OtherPixels(page, palette, count));
            }
        }
        return result;
    }

    /// <summary>Checks one skin folder. True if nothing is found.</summary>
    public static bool RunSkin(string skin, string pinguTim, TextWriter output) =>
        Check(skin, ReadPingu(pinguTim), output).Passed;

    /// <summary>Checks every boss [NOOT] folder and prints a summary table. True if nothing is found.</summary>
    public static bool RunBosses(string emdDirectory, string pinguTim, TextWriter output)
    {
        var skins = BossFolders(emdDirectory);
        if (skins.Count == 0)
            throw new FitException($"There are no boss [NOOT] folders in {emdDirectory}.");

        var pingu = ReadPingu(pinguTim);
        var results = skins.Select(x => (Name: Path.GetFileName(x), Result: Check(x, pingu, output))).ToArray();

        output.WriteLine();
        output.WriteLine("| Skin | Models | Polygons | Outside | Other pixel areas | Errors | Result |");
        output.WriteLine("|---|---|---|---|---|---|---|");
        foreach (var (name, r) in results)
        {
            output.WriteLine(
                $"| {name} | {r.Models} | {r.Polygons} | {r.Outside} | {r.Other} | {r.Errors} | {(r.Passed ? "pass" : "**fail**")} |");
        }
        return results.All(x => x.Result.Passed);
    }

    /// <summary>The boss [NOOT] folders in an EMD directory, in name order.</summary>
    public static IReadOnlyList<string> BossFolders(string emdDirectory) =>
        Directory.GetDirectories(emdDirectory)
            .Where(x => s_bossFolder.IsMatch(Path.GetFileName(x)))
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToArray();

    private sealed record SkinTotal(int Models, int Polygons, int Outside, int Other, int Errors)
    {
        public bool Passed => Outside == 0 && Other == 0 && Errors == 0;
    }

    private static TimImage ReadPingu(string path) => new(File.ReadAllBytes(path), path);

    private static SkinTotal Check(string skin, TimImage pingu, TextWriter output)
    {
        var files = Directory.GetFiles(skin).Order(StringComparer.OrdinalIgnoreCase).ToArray();
        var models = files.Where(x => Path.GetExtension(x).Equals(".emd", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (models.Length == 0)
            throw new FitException($"There are no EMD files in {skin}.");

        var total = new SkinTotal(models.Length, 0, 0, 0, 0);
        foreach (var model in models)
        {
            var name = Path.GetFileNameWithoutExtension(model);
            var label = $"{Path.GetFileName(Path.TrimEndingDirectorySeparator(skin))}/{name}";
            var tim = files.FirstOrDefault(x => Path.GetFileName(x).Equals(name + ".tim", StringComparison.OrdinalIgnoreCase));
            // A model that cannot be read fails, but the others are still checked.
            try
            {
                var result = Read(model, tim ?? throw new FitException($"There is no {name}.TIM."), pingu);
                total = total with
                {
                    Polygons = total.Polygons + result.Polygons,
                    Outside = total.Outside + result.OutsidePolygons,
                    Other = total.Other + result.Other.Count
                };
                Describe(label, result, output);
            }
            catch (Exception ex)
            {
                total = total with { Errors = total.Errors + 1 };
                output.WriteLine($"{label}: FAIL, could not be checked: {ex.Message}");
            }
        }
        return total;
    }

    private static void Describe(string label, ModelCoverage result, TextWriter output)
    {
        var verdict = result.Passed ? "PASS" : "FAIL";
        output.WriteLine(
            $"{label}: {verdict} ({result.OutsidePolygons} of {result.Polygons} polygons outside, {result.Other.Count} areas with other pixels)");
        foreach (var part in result.Outside)
        {
            var indices = new[] { ("triangles", part.Triangles), ("quads", part.Quads) }
                .Where(x => x.Item2.Count != 0)
                .Select(x => $"{x.Item2.Count} {x.Item1}: {string.Join(", ", x.Item2)}");
            output.WriteLine($"  part {part.Part}{(part.SwapIn ? " (swap-in)" : "")}: {string.Join("; ", indices)}");
        }
        foreach (var area in result.Other)
            output.WriteLine($"  TIM page {area.Page}, palette {area.Palette}: {area.Pixels} pixels are not Pingu's");
    }
}
