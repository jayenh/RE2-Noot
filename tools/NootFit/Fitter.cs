using System.Numerics;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;
using NootInventory;

namespace NootFit;

/// <summary>Replaces the mesh of a creature EMD with Pingu, keeping every other section.</summary>
public static class Fitter
{
    // The game's own limits are not documented. These are the most that any skin in the
    // Christmas pack uses, so they are known to load.
    public const int MaxPartVertices = 872;
    public const int MaxVertices = 6006;
    public const int MaxPolygons = 4893;

    /// <summary>How far each side of the finished figure may be from the wanted size.</summary>
    public const float SizeTolerance = 0.01f;

    // Md1.Builder keeps the offsets within each kind of mesh data in 16 bits.
    private const int MaxSectionBytes = ushort.MaxValue;

    public static EmdFile ReadEmd(string path)
    {
        if (new FileInfo(path).Length == 0)
            throw new FitException($"{path} is empty.");
        try
        {
            var emd = new EmdFile(BioVersion.Biohazard2, path);
            if (emd.NumChunks == 8)
                return emd;
        }
        catch (Exception ex) when (ex is not FileNotFoundException)
        {
            // Not an EMD: reported below.
        }
        throw new FitException($"{path} is not an RE2 EMD.");
    }

    /// <summary>Puts Pingu on the target's bones, with an overall extent of <paramref name="size"/>.</summary>
    public static void Fit(PinguModel pingu, EmdFile target, BoundingSize size)
    {
        var emr = Enumerable.Range(0, 3)
            .Select(target.GetEmr)
            .FirstOrDefault(x => x.Data.Length >= 8 && x.NumArmatures > 0)
            ?? throw new FitException("The target has no skeleton.");
        var boneCount = emr.NumParts;
        var parents = Skeleton.FromChildren(Enumerable.Range(0, boneCount)
            .Select(i => (IReadOnlyList<int>)emr.GetArmatureParts(i).ToArray().Select(x => (int)x).ToArray())
            .ToArray()).Parents;
        var joints = Enumerable.Range(0, boneCount)
            .Select(emr.GetFinalPosition)
            .Select(x => new Vector3(x.x, x.y, x.z))
            .ToArray();

        // Mesh parts after the last bone are spares that the game swaps in, e.g. for lost limbs.
        var oldParts = target.Md1.ToBuilder().Parts;
        if (oldParts.Count < boneCount)
            throw new FitException($"The target has {boneCount} bones but only {oldParts.Count} mesh parts.");
        var oldBoxes = oldParts
            .Select(x => x.Positions.Count == 0 ? (Box?)null : Box.Around(x.Positions.Select(Shape.ToVector)))
            .ToArray();

        var plan = BodyPlan.Create(parents, joints.Select((joint, i) => oldBoxes[i]?.Offset(joint)).ToArray());
        var figure = Assemble(pingu, plan, bone => oldBoxes[bone]!.Value.Offset(joints[bone]));
        var segments = Enumerable.Range(0, boneCount)
            .Select(i => figure.TryGetValue(i, out var shape) ? shape.Move(-joints[i]) : pingu.Speck)
            .ToArray();
        var scale = ScaleToSize(segments, joints, size);

        var visible = figure.Keys.Order().ToArray();
        Shape ShapeFor(int part)
        {
            if (part >= boneCount)
            {
                // Dress a spare like the bone whose old mesh it most resembles.
                if (oldBoxes[part] is not Box box || box.LongestSide < visible.Min(x => oldBoxes[x]!.Value.LongestSide) / 2)
                    return pingu.Speck;
                part = visible.MinBy(x => Difference(oldBoxes[x]!.Value, box));
            }
            return figure.ContainsKey(part) ? segments[part].Scale(scale) : segments[part];
        }

        var mesh = new Md1.Builder();
        for (var i = 0; i < oldParts.Count; i++)
            mesh.Parts.Add(ShapeFor(i).ToPart(MorphVertices(target, oldParts, i, boneCount)));
        CheckLimits(mesh);
        target.Md1 = mesh.ToMesh();
    }

    /// <summary>Places the pieces of Pingu over the target's own parts. The result is by bone.</summary>
    private static Dictionary<int, Shape> Assemble(PinguModel pingu, BodyPlan plan, Func<int, Box> boxOf)
    {
        var figure = new Dictionary<int, Shape>();

        // Stretches a piece over several bones, then gives each the slice that covers it.
        void Drape(Shape piece, IReadOnlyList<int> bones, int axis)
        {
            var fitted = piece.FitTo(Box.Around(bones.Select(boxOf)));
            foreach (var bone in bones)
            {
                var box = boxOf(bone);
                var slice = fitted.Slice(axis, box.Min[axis], box.Max[axis]);
                figure[bone] = slice.Faces.Count == 0 ? pingu.Limb.FitTo(box) : slice;
            }
        }

        var trunk = Box.Around(plan.Torso.Select(boxOf));
        var upright = trunk.Size.Y >= trunk.Size.X;
        Shape Pose(Shape piece) => upright ? piece.Rotate(StandUp) : piece;
        var skull = pingu.Skull;
        var neck = new Vector3(skull.Centre.X, skull.Max.Y, skull.Centre.Z);

        var body = Pose(pingu.Torso);
        if (plan.Head == -1)
        {
            // Nothing to put the head on, so the trunk shows all of Pingu, looking forward.
            var top = new Vector3(body.Bounds.Centre.X, body.Bounds.Min.Y, body.Bounds.Centre.Z);
            body = Shape.Join([
                body, upright ? pingu.Head.Move(top - neck) : pingu.Head,
                .. pingu.Wings.Concat(pingu.Feet).Select(Pose)]);
        }
        Drape(body, plan.Torso, upright ? 1 : 0);

        if (plan.Head != -1)
        {
            // Scaled evenly to stay round, and resting where the old head did.
            var box = boxOf(plan.Head);
            var scale = MathF.Max(box.Size.Y / skull.Size.Y, MathF.Cbrt(box.Volume / skull.Volume));
            figure[plan.Head] = pingu.Head
                .Move(-neck)
                .Scale(new Vector3(scale))
                .Move(new Vector3(box.Centre.X, box.Max.Y, box.Centre.Z));
        }

        foreach (var arm in plan.Arms)
        {
            var reach = Box.Around(arm.Select(boxOf));
            var side = reach.Centre.Z > trunk.Centre.Z ? 1 : 0;
            var axis = LongestAxis(reach.Size);
            var outward = reach.Centre[axis] >= trunk.Centre[axis];
            Drape(pingu.Wings[side].Rotate(PointWing(axis, outward)), arm, axis);
        }
        foreach (var bone in plan.Legs.Concat(plan.Other))
        {
            var box = boxOf(bone);
            Func<Vector3, Vector3> turn = LongestAxis(box.Size) switch
            {
                0 => StandUp,
                2 => PointWing(2, true),
                _ => v => v
            };
            figure[bone] = pingu.Limb.Rotate(turn).FitTo(box);
        }
        foreach (var bone in plan.Feet)
        {
            var side = boxOf(bone).Centre.Z > trunk.Centre.Z ? 1 : 0;
            figure[bone] = pingu.Feet[side].Rotate(StandUp).FitTo(boxOf(bone));
        }
        return figure;
    }

    /// <summary>Turns something lying on its front (head to +X) upright (head to -Y).</summary>
    private static Vector3 StandUp(Vector3 v) => new(v.Y, -v.X, v.Z);

    /// <summary>Turns a wing, which hangs down in the source model, to point along an axis.</summary>
    private static Func<Vector3, Vector3> PointWing(int axis, bool positive) => (axis, positive) switch
    {
        (0, true) => v => new Vector3(v.Y, -v.X, v.Z),
        (0, false) => v => new Vector3(-v.Y, v.X, v.Z),
        (2, true) => v => new Vector3(v.X, -v.Z, v.Y),
        (2, false) => v => new Vector3(v.X, v.Z, -v.Y),
        // An upright arm is wanted hanging whichever side of the trunk's centre it is on.
        _ => v => v
    };

    private static int LongestAxis(Vector3 size) =>
        size.Y >= size.X && size.Y >= size.Z ? 1 : size.X >= size.Z ? 0 : 2;

    private static float Difference(Box a, Box b)
    {
        var d = Vector3.Abs(a.Min - b.Min) + Vector3.Abs(a.Max - b.Max);
        return d.X + d.Y + d.Z;
    }

    /// <summary>Finds how much to stretch every segment about its joint for the figure to have this size.</summary>
    private static Vector3 ScaleToSize(Shape[] segments, Vector3[] joints, BoundingSize size)
    {
        var boxes = segments.Select(x => x.Bounds).ToArray();
        var wanted = new Vector3(size.X, size.Y, size.Z);
        var result = Vector3.One;
        for (var axis = 0; axis < 3; axis++)
        {
            float Extent(float scale) =>
                boxes.Select((box, i) => joints[i][axis] + box.Max[axis] * scale).Max() -
                boxes.Select((box, i) => joints[i][axis] + box.Min[axis] * scale).Min();

            // Leave a figure that is already close alone. Otherwise the specks on unused bones
            // could make the size of a creature with nothing on its outer bones unreachable.
            if (MathF.Abs(Extent(1) - wanted[axis]) <= wanted[axis] * SizeTolerance)
                continue;

            var (low, high) = (0.1f, 10f);
            if (Extent(low) > wanted[axis] || Extent(high) < wanted[axis])
            {
                throw new FitException(
                    $"Pingu cannot be stretched over this skeleton to the size {size.X} x {size.Y} x {size.Z}. " +
                    "That size is from the inventory: check that --id is the target's ID and that the skeletons match.");
            }
            for (var i = 0; i < 30; i++)
            {
                var half = (low + high) / 2;
                if (Extent(half) < wanted[axis])
                    low = half;
                else
                    high = half;
            }
            result[axis] = high;
        }
        return result;
    }

    /// <summary>
    /// The number of vertices to keep unused at the start of a part. The morph section, which
    /// is not changed, holds new positions for the first vertices of some of the target's parts.
    /// </summary>
    private static int MorphVertices(EmdFile target, List<Md1.Builder.Part> oldParts, int part, int boneCount)
    {
        var morph = target.GetMorph(0).Data;
        if (morph.Length < 20)
            return 0;

        // A reskin can have a smaller spare (e.g. a licker's tongue) than the morph data was made
        // for. The size in bytes of the first set of positions is at 16. MorphData misreads it.
        var first = BitConverter.ToInt32(morph.Span[16..]) / 6;
        return part < boneCount ? oldParts[part].Positions.Count : Math.Max(oldParts[part].Positions.Count, first);
    }

    public static void CheckLimits(Md1.Builder mesh)
    {
        void Check(string what, int count, int limit)
        {
            if (count > limit)
                throw new FitException($"The mesh has {count} {what}, but the limit is {limit}.");
        }

        for (var i = 0; i < mesh.Parts.Count; i++)
            Check($"vertices in part {i}", mesh.Parts[i].Positions.Count, MaxPartVertices);
        var polygons = mesh.Parts.Sum(x => x.Triangles.Count + x.Quads.Count);
        Check("vertices", mesh.Parts.Sum(x => x.Positions.Count), MaxVertices);
        Check("polygons", polygons, MaxPolygons);
        Check("bytes of vertices", mesh.Parts.Sum(x => x.Positions.Count) * 8, MaxSectionBytes);
        Check("bytes of normals", mesh.Parts.Sum(x => x.Normals.Count) * 8, MaxSectionBytes);
        Check("bytes of polygons", mesh.Parts.Sum(x => x.Triangles.Count * 12 + x.Quads.Count * 16), MaxSectionBytes);
        if (polygons == 0)
            throw new FitException("The mesh is empty.");
    }
}
