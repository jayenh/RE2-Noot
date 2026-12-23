using IntelOrca.Biohazard.Model;

namespace NootFit;

/// <summary>The average colour of what a part samples, in total or in one region.</summary>
public sealed record Sample(int Texels, Rgb Average);

/// <summary>What one mesh part takes from its TIM.</summary>
/// <param name="Outside">The number of sampled texels that the TIM has no page or palette for.</param>
/// <param name="Total">Null if the part has no texels inside the TIM.</param>
/// <param name="Regions">The same by region of the Pingu texture, so only of use for Pingu models.</param>
public sealed record PartAudit(
    int Part, int MinU, int MinV, int MaxU, int MaxV,
    IReadOnlyList<int> Pages, IReadOnlyList<int> Palettes,
    int Outside, Sample? Total, IReadOnlyDictionary<TextureRegion, Sample> Regions);

/// <summary>Reports which texels, and so which colours, each part of a mesh is drawn with.</summary>
public static class TextureAudit
{
    private readonly record struct Texel(int U, int V, int Page, int Palette);

    /// <param name="mesh">The mesh whose UVs to follow.</param>
    /// <param name="tim">The TIM to sample.</param>
    /// <param name="page">Samples this page instead of the ones in the mesh, as the game may.</param>
    /// <param name="palette">Likewise for the palette.</param>
    public static IReadOnlyList<PartAudit> Read(Md1 mesh, TimImage tim, int? page = null, int? palette = null)
    {
        var result = new List<PartAudit>();
        var parts = mesh.ToBuilder().Parts;
        for (var i = 0; i < parts.Count; i++)
        {
            var texels = new HashSet<Texel>();
            void Add(int clut, int pageId, params (int U, int V)[] corners)
            {
                foreach (var (u, v) in Cover(corners[0], corners[1], corners[2]))
                    texels.Add(new Texel(u, v, page ?? Texture.PageOf(pageId), palette ?? Texture.PaletteOf(clut)));
            }
            foreach (var t in parts[i].TriangleTextures)
                Add(t.clutId, t.page, (t.u0, t.v0), (t.u1, t.v1), (t.u2, t.v2));
            foreach (var t in parts[i].QuadTextures)
            {
                Add(t.clutId, t.page, (t.u0, t.v0), (t.u1, t.v1), (t.u2, t.v2));
                Add(t.clutId, t.page, (t.u1, t.v1), (t.u3, t.v3), (t.u2, t.v2));
            }
            if (texels.Count != 0)
                result.Add(Summarise(i, texels, tim));
        }
        return result;
    }

    private static PartAudit Summarise(int part, HashSet<Texel> texels, TimImage tim)
    {
        var inside = texels
            .Where(x => x.Page * tim.PageWidth + x.U < tim.Width && x.V < tim.Height &&
                x.Palette >= 0 && x.Palette < tim.Palettes)
            .Select(x => (
                Region: PinguTexture.RegionAt(x.U, x.V),
                Colour: tim.ColourAt(x.Page * tim.PageWidth + x.U, x.V, x.Palette)))
            .ToArray();
        return new PartAudit(
            part, texels.Min(x => x.U), texels.Min(x => x.V), texels.Max(x => x.U), texels.Max(x => x.V),
            [.. texels.Select(x => x.Page).Distinct().Order()],
            [.. texels.Select(x => x.Palette).Distinct().Order()],
            texels.Count - inside.Length,
            inside.Length == 0 ? null : Average(inside.Select(x => x.Colour)),
            inside.Where(x => x.Region != null)
                .GroupBy(x => x.Region!, x => x.Colour)
                .ToDictionary(x => x.Key, Average));
    }

    private static Sample Average(IEnumerable<Rgb> colours)
    {
        var all = colours.ToArray();
        int Mean(Func<Rgb, int> channel) => (int)Math.Round(all.Average(channel));
        return new Sample(all.Length, new Rgb(Mean(x => x.R), Mean(x => x.G), Mean(x => x.B)));
    }

    /// <summary>The texels in a triangle, including its edges. It may be a line or a single point.</summary>
    private static IEnumerable<(int U, int V)> Cover((int U, int V) a, (int U, int V) b, (int U, int V) c)
    {
        static int Side((int U, int V) from, (int U, int V) to, int u, int v) =>
            (to.U - from.U) * (v - from.V) - (u - from.U) * (to.V - from.V);

        for (var v = Math.Min(a.V, Math.Min(b.V, c.V)); v <= Math.Max(a.V, Math.Max(b.V, c.V)); v++)
        {
            for (var u = Math.Min(a.U, Math.Min(b.U, c.U)); u <= Math.Max(a.U, Math.Max(b.U, c.U)); u++)
            {
                var (x, y, z) = (Side(a, b, u, v), Side(b, c, u, v), Side(c, a, u, v));
                if (x >= 0 && y >= 0 && z >= 0 || x <= 0 && y <= 0 && z <= 0)
                    yield return (u, v);
            }
        }
    }
}
