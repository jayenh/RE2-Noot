using System.Numerics;
using IntelOrca.Biohazard.Model;

namespace NootFit;

public readonly record struct Box(Vector3 Min, Vector3 Max)
{
    public Vector3 Size => Max - Min;
    public Vector3 Centre => (Min + Max) / 2;
    public float LongestSide => MathF.Max(Size.X, MathF.Max(Size.Y, Size.Z));
    public float Volume => Size.X * Size.Y * Size.Z;
    public Box Offset(Vector3 by) => new(Min + by, Max + by);

    public static Box Around(IEnumerable<Vector3> points) => points.Aggregate(
        new Box(new Vector3(float.MaxValue), new Vector3(float.MinValue)),
        (box, p) => new Box(Vector3.Min(box.Min, p), Vector3.Max(box.Max, p)));

    public static Box Around(IEnumerable<Box> boxes) => Around(boxes.SelectMany(x => new[] { x.Min, x.Max }));
}

public readonly record struct Corner(Vector3 Position, Vector3 Normal, Vector2 Uv);

public readonly record struct Face(Corner A, Corner B, Corner C, ushort Clut, ushort Page)
{
    public IEnumerable<Corner> Corners => [A, B, C];
}

/// <summary>A set of textured triangles that can be moved, stretched and cut.</summary>
public sealed class Shape(IEnumerable<Face> faces)
{
    // The length of the normals in the Pingu model.
    private const float NormalLength = 4276;

    public IReadOnlyList<Face> Faces { get; } = faces.ToArray();
    public Box Bounds => Box.Around(Faces.SelectMany(x => x.Corners).Select(x => x.Position));

    public static Shape Join(params Shape[] shapes) => new(shapes.SelectMany(x => x.Faces));

    public static Shape FromPart(Md1.Builder.Part part, Vector3 origin)
    {
        Corner At(int v, int n, byte tu, byte tv) =>
            new(ToVector(part.Positions[v]) + origin, ToVector(part.Normals[n]), new Vector2(tu, tv));

        var faces = new List<Face>();
        foreach (var (p, t) in part.Triangles.Zip(part.TriangleTextures))
        {
            faces.Add(new Face(
                At(p.v0, p.n0, t.u0, t.v0), At(p.v1, p.n1, t.u1, t.v1), At(p.v2, p.n2, t.u2, t.v2),
                t.clutId, t.page));
        }
        foreach (var (p, t) in part.Quads.Zip(part.QuadTextures))
        {
            var b = At(p.v1, p.n1, t.u1, t.v1);
            var c = At(p.v2, p.n2, t.u2, t.v2);
            faces.Add(new Face(At(p.v0, p.n0, t.u0, t.v0), b, c, t.clutId, t.page));
            faces.Add(new Face(b, At(p.v3, p.n3, t.u3, t.v3), c, t.clutId, t.page));
        }
        return new Shape(faces);
    }

    public static Vector3 ToVector(Md1.Vector v) => new(v.x, v.y, v.z);

    /// <summary>A closed, low-polygon ellipsoid textured with a single point of the TIM.</summary>
    public static Shape Ellipsoid(Face colour, int sides = 8, int rings = 5)
    {
        Corner At(int ring, int side)
        {
            var (sin, y) = MathF.SinCos(MathF.PI * ring / rings);
            var (z, x) = MathF.SinCos(2 * MathF.PI * (side % sides) / sides);
            var p = new Vector3(x * sin, y, z * sin);
            return new Corner(p, p * NormalLength, colour.A.Uv);
        }

        var faces = new List<Face>();
        for (var ring = 0; ring < rings; ring++)
        {
            for (var side = 0; side < sides; side++)
            {
                var (a, b) = (At(ring, side), At(ring, side + 1));
                var (c, d) = (At(ring + 1, side), At(ring + 1, side + 1));
                if (ring != 0)
                    faces.Add(new Face(a, b, c, colour.Clut, colour.Page));
                if (ring != rings - 1)
                    faces.Add(new Face(b, d, c, colour.Clut, colour.Page));
            }
        }
        return new Shape(faces);
    }

    /// <summary>A closed octahedron, the smallest shape used, textured with a single point of the TIM.</summary>
    public static Shape Octahedron(Face colour)
    {
        Corner At(Vector3 p) => new(p, p * NormalLength, colour.A.Uv);

        var faces = new List<Face>();
        foreach (var x in new[] { Vector3.UnitX, -Vector3.UnitX })
        {
            foreach (var y in new[] { Vector3.UnitY, -Vector3.UnitY })
            {
                foreach (var z in new[] { Vector3.UnitZ, -Vector3.UnitZ })
                {
                    // Every other face is mirrored, so is turned to face outwards.
                    var (b, c) = x.X * y.Y * z.Z > 0 ? (y, z) : (z, y);
                    faces.Add(new Face(At(x), At(b), At(c), colour.Clut, colour.Page));
                }
            }
        }
        return new Shape(faces);
    }

    private Shape Map(Func<Vector3, Vector3> position, Func<Vector3, Vector3> normal)
    {
        Corner Apply(Corner c) => c with { Position = position(c.Position), Normal = normal(c.Normal) };
        return new Shape(Faces.Select(x => x with { A = Apply(x.A), B = Apply(x.B), C = Apply(x.C) }));
    }

    public Shape Rotate(Func<Vector3, Vector3> rotation) => Map(rotation, rotation);

    public Shape Move(Vector3 by) => Map(p => p + by, n => n);

    public Shape Recolour(Func<Vector2, Vector2> uv)
    {
        Corner Apply(Corner c) => c with { Uv = uv(c.Uv) };
        return new Shape(Faces.Select(x => x with { A = Apply(x.A), B = Apply(x.B), C = Apply(x.C) }));
    }

    /// <summary>
    /// Lowers the detail by merging the vertices in each cell of a grid, other than those of the
    /// faces that show Pingu's eyes.
    /// </summary>
    public Shape Merge(float cell)
    {
        var eyes = Faces
            .Where(x => PinguTexture.ShowsEye(x.Corners.Select(c => c.Uv)))
            .SelectMany(x => x.Corners)
            .Select(x => x.Position)
            .ToHashSet();
        var merged = new Dictionary<Vector3, Vector3>();
        Vector3 Snap(Vector3 position)
        {
            if (eyes.Contains(position))
                return position;
            var p = position / cell;
            var key = new Vector3(MathF.Floor(p.X), MathF.Floor(p.Y), MathF.Floor(p.Z));
            return merged.TryAdd(key, position) ? position : merged[key];
        }
        return Map(Snap, n => n);
    }

    /// <summary>
    /// <see cref="Merge"/> for each separate piece, with cells of a share of its size. Each vertex
    /// then has one normal, so that the normals get fewer too.
    /// </summary>
    public Shape Simplify(float share)
    {
        var merged = Join([.. Components().Select(x => x.Merge(x.Bounds.LongestSide * share))]);
        var normals = new Dictionary<Vector3, Vector3>();
        Corner Apply(Corner c)
        {
            normals.TryAdd(c.Position, c.Normal);
            return c with { Normal = normals[c.Position] };
        }
        // Faces with two corners merged have no area.
        return new Shape(merged.Faces
            .Where(x => x.A.Position != x.B.Position && x.B.Position != x.C.Position && x.C.Position != x.A.Position)
            .Select(x => x with { A = Apply(x.A), B = Apply(x.B), C = Apply(x.C) })
            .ToArray());
    }

    public Shape ClampHeight(float min, float max) =>
        Map(p => p with { Y = Math.Clamp(p.Y, min, max) }, n => n);

    public Shape Scale(Vector3 by) => Map(p => p * by, n =>
    {
        var scaled = n / by;
        return scaled == Vector3.Zero ? n : Vector3.Normalize(scaled) * NormalLength;
    });

    public Shape FitTo(Box box)
    {
        var from = Bounds;
        var scale = Vector3.Max(box.Size, Vector3.One) / Vector3.Max(from.Size, Vector3.One * 0.001f);
        return Move(-from.Centre).Scale(scale).Move(box.Centre);
    }

    /// <summary>Splits the shape into groups of faces that share vertices.</summary>
    public IReadOnlyList<Shape> Components()
    {
        var parent = new Dictionary<Vector3, Vector3>();
        Vector3 Find(Vector3 p)
        {
            while (parent.TryAdd(p, p) || parent[p] != p)
                p = parent[p];
            return p;
        }
        foreach (var face in Faces)
        {
            parent[Find(face.B.Position)] = Find(face.A.Position);
            parent[Find(face.C.Position)] = Find(face.A.Position);
        }
        return Faces.GroupBy(x => Find(x.A.Position)).Select(x => new Shape(x)).ToArray();
    }

    /// <summary>Keeps what is between two planes across an axis (0 = X, 1 = Y, 2 = Z), closing the cuts.</summary>
    /// <param name="cap">The point of the TIM that colours the closed cuts.</param>
    public Shape Slice(int axis, float min, float max, Vector2 cap) => Cut(axis, min, 1, cap).Cut(axis, max, -1, cap);

    private Shape Cut(int axis, float plane, int side, Vector2 cap)
    {
        float Distance(Corner c) => (c.Position[axis] - plane) * side;

        var faces = new List<Face>();
        var cuts = new List<(Corner Start, Corner End, Face Source)>();
        foreach (var face in Faces)
        {
            Corner[] corners = [face.A, face.B, face.C];
            var kept = new List<Corner>();
            Corner? leaving = null, entering = null;
            for (var i = 0; i < 3; i++)
            {
                var (a, b) = (corners[i], corners[(i + 1) % 3]);
                var (da, db) = (Distance(a), Distance(b));
                if (da >= 0)
                    kept.Add(a);
                if (da >= 0 == db >= 0)
                    continue;

                var t = da / (da - db);
                var cut = new Corner(
                    Vector3.Lerp(a.Position, b.Position, t),
                    Vector3.Lerp(a.Normal, b.Normal, t),
                    Vector2.Lerp(a.Uv, b.Uv, t));
                kept.Add(cut);
                if (da >= 0)
                    leaving = cut;
                else
                    entering = cut;
            }
            for (var i = 2; i < kept.Count; i++)
                faces.Add(face with { A = kept[0], B = kept[i - 1], C = kept[i] });
            if (leaving is Corner start && entering is Corner end)
                cuts.Add((start, end, face));
        }

        if (cuts.Count != 0)
        {
            var normal = Vector3.Zero;
            normal[axis] = -side * NormalLength;
            var centre = Box.Around(cuts.Select(x => x.Start.Position)).Centre;
            foreach (var (start, end, source) in cuts)
            {
                faces.Add(source with
                {
                    A = end with { Normal = normal, Uv = cap },
                    B = start with { Normal = normal, Uv = cap },
                    C = new Corner(centre, normal, cap)
                });
            }
        }
        return new Shape(faces);
    }

    /// <summary>Converts to an MD1 part, which starts with <paramref name="reserved"/> unused vertices.</summary>
    /// <param name="padding">Where to put the unused vertices, or null for the first corner.</param>
    public Md1.Builder.Part ToPart(int reserved, Vector3? padding = null)
    {
        var part = new Md1.Builder.Part();
        var positions = new Dictionary<Md1.Vector, ushort>();
        var normals = new Dictionary<Md1.Vector, ushort>();
        part.Positions.AddRange(Enumerable.Repeat(ToMd1(padding ?? Faces[0].A.Position), reserved));

        foreach (var face in Faces)
        {
            Md1.Vector[] p = [.. face.Corners.Select(x => ToMd1(x.Position))];
            // Rounding can flatten the smallest faces to nothing.
            if (p[0].Equals(p[1]) || p[1].Equals(p[2]) || p[2].Equals(p[0]))
                continue;

            var v = p.Select(x => IndexOf(positions, part.Positions, x)).ToArray();
            var n = face.Corners.Select(x => IndexOf(normals, part.Normals, ToMd1(x.Normal))).ToArray();
            part.Triangles.Add(new Md1.Triangle
            {
                v0 = v[0], v1 = v[1], v2 = v[2],
                n0 = n[0], n1 = n[1], n2 = n[2]
            });
            part.TriangleTextures.Add(new Md1.TriangleTexture
            {
                u0 = ToByte(face.A.Uv.X), v0 = ToByte(face.A.Uv.Y),
                u1 = ToByte(face.B.Uv.X), v1 = ToByte(face.B.Uv.Y),
                u2 = ToByte(face.C.Uv.X), v2 = ToByte(face.C.Uv.Y),
                clutId = face.Clut,
                page = face.Page
            });
        }
        return part;
    }

    private static ushort IndexOf(Dictionary<Md1.Vector, ushort> indices, List<Md1.Vector> list, Md1.Vector value)
    {
        if (!indices.TryGetValue(value, out var index))
        {
            if (list.Count > ushort.MaxValue)
                throw new FitException($"A mesh part has more than {ushort.MaxValue + 1} vertices or normals.");
            indices[value] = index = (ushort)list.Count;
            list.Add(value);
        }
        return index;
    }

    private static byte ToByte(float value) => (byte)Math.Clamp(MathF.Round(value), 0, 255);

    private static Md1.Vector ToMd1(Vector3 v) => new(ToShort(v.X), ToShort(v.Y), ToShort(v.Z));

    private static short ToShort(float value)
    {
        var rounded = MathF.Round(value);
        if (!(rounded >= short.MinValue && rounded <= short.MaxValue))
            throw new FitException($"A vertex coordinate ({rounded}) does not fit in the 16 bits an EMD allows.");
        return (short)rounded;
    }
}
