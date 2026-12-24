using System.Numerics;
using IntelOrca.Biohazard.Model;

namespace NootFit;

/// <summary>
/// Merges pairs of triangles into quads, which take 32 bytes of an EMD where two triangles take
/// 48. Vertices and normals are not touched, as the morph data refers to vertices by index.
/// </summary>
public static class QuadMerger
{
    /// <summary>The most, in degrees, that two triangles can be folded and still count as flat.</summary>
    public const float MaxFold = 5;

    // The sine of the smallest turn at a corner. Less than this is a straight edge.
    private const float MinTurn = 0.01f;

    /// <summary>A corner as it is stored: a quad only has room for one of these at each vertex.</summary>
    private readonly record struct Point(ushort Vertex, ushort Normal, byte U, byte V);

    private sealed record Triangle(Point[] Points, ushort Clut, ushort Page);

    public static void Merge(Md1.Builder.Part part)
    {
        var triangles = part.Triangles.Zip(part.TriangleTextures, (p, t) => new Triangle(
            [new(p.v0, p.n0, t.u0, t.v0), new(p.v1, p.n1, t.u1, t.v1), new(p.v2, p.n2, t.u2, t.v2)],
            t.clutId, t.page)).ToArray();

        // Neighbours that face the same way run along their shared edge in opposite directions.
        var edges = triangles
            .SelectMany((x, i) => Enumerable.Range(0, 3).Select(side => (
                Edge: (x.Points[side], x.Points[(side + 1) % 3]), At: (Index: i, Side: side))))
            .ToLookup(x => x.Edge, x => x.At);

        var merged = new bool[triangles.Length];
        for (var i = 0; i < triangles.Length; i++)
        {
            for (var side = 0; side < 3 && !merged[i]; side++)
            {
                // The reader (Shape.FromPart) splits a quad into 0, 1, 2 and 1, 3, 2, so the
                // shared edge has to be from 1 to 2 for the surface to stay exactly the same.
                var first = triangles[i];
                var p1 = first.Points[side];
                var p2 = first.Points[(side + 1) % 3];
                var p0 = first.Points[(side + 2) % 3];
                foreach (var (j, otherSide) in edges[(p2, p1)])
                {
                    var second = triangles[j];
                    var p3 = second.Points[(otherSide + 2) % 3];
                    if (j <= i || merged[j] || first.Page != second.Page || first.Clut != second.Clut ||
                        !IsFlatAndConvex(part, p0, p1, p2, p3))
                        continue;

                    merged[i] = merged[j] = true;
                    part.Quads.Add(new Md1.Quad
                    {
                        v0 = p0.Vertex, v1 = p1.Vertex, v2 = p2.Vertex, v3 = p3.Vertex,
                        n0 = p0.Normal, n1 = p1.Normal, n2 = p2.Normal, n3 = p3.Normal
                    });
                    part.QuadTextures.Add(new Md1.QuadTexture
                    {
                        u0 = p0.U, v0 = p0.V, u1 = p1.U, v1 = p1.V,
                        u2 = p2.U, v2 = p2.V, u3 = p3.U, v3 = p3.V,
                        clutId = first.Clut,
                        page = first.Page
                    });
                    break;
                }
            }
        }

        for (var i = merged.Length - 1; i >= 0; i--)
        {
            if (merged[i])
            {
                part.Triangles.RemoveAt(i);
                part.TriangleTextures.RemoveAt(i);
            }
        }
    }

    private static bool IsFlatAndConvex(Md1.Builder.Part part, Point p0, Point p1, Point p2, Point p3)
    {
        // In order around the outside.
        Vector3[] outline = [.. new[] { p0, p1, p3, p2 }.Select(x => Shape.ToVector(part.Positions[x.Vertex]))];
        var a = Vector3.Cross(outline[1] - outline[0], outline[3] - outline[0]);
        var b = Vector3.Cross(outline[3] - outline[2], outline[1] - outline[2]);
        if (a == Vector3.Zero || b == Vector3.Zero ||
            Vector3.Dot(Vector3.Normalize(a), Vector3.Normalize(b)) < MathF.Cos(MaxFold * MathF.PI / 180))
            return false;

        var up = Vector3.Normalize(a + b);
        for (var i = 0; i < 4; i++)
        {
            var before = Vector3.Normalize(outline[i] - outline[(i + 3) % 4]);
            var after = Vector3.Normalize(outline[(i + 1) % 4] - outline[i]);
            if (Vector3.Dot(Vector3.Cross(before, after), up) < MinTurn)
                return false;
        }
        return true;
    }
}
