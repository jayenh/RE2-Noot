using System.Numerics;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;
using NootInventory;

namespace NootFit;

/// <summary>The scale of Pingu's height, and of his depth (X) and width (Z).</summary>
public readonly record struct FitScale(float Uniform, float Depth, float Width);

/// <summary>Replaces the mesh of a creature EMD with Pingu, keeping every other section.</summary>
public static class Fitter
{
    // The game's own limits are not documented. These are the most that any skin in the
    // Christmas pack uses, so they are known to load.
    public const int MaxPartVertices = 872;
    public const int MaxVertices = 6006;
    public const int MaxPolygons = 4893;

    /// <summary>The most that Pingu's width or depth is stretched beyond the scale of his height.</summary>
    public const float MaxWidthStretch = 1.3f;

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

    /// <summary>
    /// Puts Pingu on the target's bones, as tall as <paramref name="size"/> and no thinner than
    /// Pingu is. The feet are on the floor of the target's unposed figure.
    /// </summary>
    /// <param name="id">The enemy ID. Those with a <see cref="BossPlan"/> are fitted by that.</param>
    /// <param name="quads">Whether to merge flat pairs of triangles, of a boss or a budgeted enemy.</param>
    /// <param name="budgeted">
    /// Whether the mesh has a size budget, so that an enemy which is not a boss gets quads and
    /// small spare parts too.
    /// </param>
    public static FitScale Fit(
        PinguModel pingu, EmdFile target, BoundingSize size, int? id = null, bool quads = true, bool budgeted = false)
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

        var boxes = joints.Select((joint, i) => oldBoxes[i]?.Offset(joint)).ToArray();
        if (id is int boss && BossPlan.For(boss) is BossPlan bossPlan)
            return FitBoss(pingu, bossPlan, target, size, joints, oldParts, oldBoxes, boxes, quads);

        var plan = BodyPlan.Create(parents, boxes);
        var floor = Box.Around(boxes.OfType<Box>()).Max.Y;
        var (figure, scale) = Assemble(pingu, plan, bone => boxes[bone]!.Value, size, floor);

        // Keep wings and limbs from reaching past the top of the figure or through the floor,
        // then stand it on the floor, in case nothing reaches it (a creature with no legs).
        foreach (var bone in figure.Keys)
            figure[bone] = figure[bone].ClampHeight(floor - size.Y, floor);
        var drop = new Vector3(0, floor - figure.Values.Max(x => x.Bounds.Max.Y), 0);
        var segments = Enumerable.Range(0, boneCount)
            .Select(i => figure.TryGetValue(i, out var shape) ? shape.Move(drop - joints[i]) : pingu.Speck)
            .ToArray();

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
            return segments[part];
        }

        // A spare smaller than the body is a small shape of its size, instead of a copy of a bone's mesh.
        var body = oldBoxes[plan.Torso[0]]!.Value;
        var mesh = new Md1.Builder();
        for (var i = 0; i < oldParts.Count; i++)
        {
            var shape = ShapeFor(i);
            var small = budgeted && i >= boneCount && shape != pingu.Speck && oldBoxes[i]!.Value.Volume < body.Volume;
            if (small)
                shape = pingu.Filler.FitTo(oldBoxes[i]!.Value);
            var part = shape.ToPart(MorphVertices(target, oldParts, i, boneCount), small ? shape.Bounds.Centre : null);
            if (budgeted && quads)
                QuadMerger.Merge(part);
            mesh.Parts.Add(part);
        }
        CheckLimits(mesh);
        target.Md1 = mesh.ToMesh();
        return scale;
    }

    private static FitScale FitBoss(
        PinguModel pingu, BossPlan plan, EmdFile target, BoundingSize size,
        Vector3[] joints, List<Md1.Builder.Part> oldParts, Box?[] oldBoxes, Box?[] boxes, bool quads)
    {
        if (plan.Bones != joints.Length)
            throw new FitException($"The target has {joints.Length} bones, but this boss has {plan.Bones}.");

        var boss = new BossFit(pingu, plan);
        var (figure, scale) = boss.Assemble(
            boxes, new Vector3(size.X, size.Y, size.Z), plan.Crouches ? BossFit.Crouch(target, joints[0].Y) : 0);
        var mesh = new Md1.Builder();
        for (var i = 0; i < oldParts.Count; i++)
        {
            var shape = pingu.Speck;
            if (i >= joints.Length)
                shape = oldBoxes[i] is Box box ? boss.Spare(box, oldBoxes[plan.Body]!.Value) : pingu.Speck;
            else if (figure.TryGetValue(i, out var piece))
                shape = piece.Move(-joints[i]);
            var part = boss.ToPart(shape, MorphVertices(target, oldParts, i, joints.Length),
                i >= joints.Length ? shape.Bounds.Centre : null);
            if (quads)
                QuadMerger.Merge(part);
            mesh.Parts.Add(part);
        }
        CheckLimits(mesh);
        target.Md1 = mesh.ToMesh();
        return scale;
    }

    /// <summary>
    /// Places the pieces of Pingu over the target's own parts. The result is by bone. His head,
    /// body, wings and feet all have one scale, so that he keeps his own proportions.
    /// </summary>
    private static (Dictionary<int, Shape>, FitScale) Assemble(
        PinguModel pingu, BodyPlan plan, Func<int, Box> boxOf, BoundingSize size, float floor)
    {
        var figure = new Dictionary<int, Shape>();

        var trunk = Box.Around(plan.Torso.Select(boxOf));
        var upright = trunk.Size.Y >= trunk.Size.X;
        Shape Pose(Shape piece) => upright ? piece.Rotate(StandUp) : piece;
        var skull = pingu.Skull;
        var neck = new Vector3(skull.Centre.X, skull.Max.Y, skull.Centre.Z);

        // The whole of Pingu, as he would stand (or lie) on his own.
        var body = Pose(pingu.Torso);
        var head = pingu.Head;
        if (upright)
            head = head.Move(new Vector3(body.Bounds.Centre.X, body.Bounds.Min.Y, body.Bounds.Centre.Z) - neck);
        var whole = Shape.Join([body, head, .. pingu.Wings.Concat(pingu.Feet).Select(Pose)]);
        var natural = whole.Bounds;

        var uniform = size.Y / natural.Size.Y;
        float Widen(float wanted, float own) =>
            Math.Clamp(wanted / (own * uniform), 1, MaxWidthStretch) * uniform;
        var stretch = new Vector3(Widen(size.X, natural.Size.X), uniform, Widen(size.Z, natural.Size.Z));

        // Scales a piece, keeping its height above the floor and centring it over a box.
        Shape Stand(Shape piece, Vector3 centre, Box over) => piece
            .Move(-new Vector3(centre.X, natural.Max.Y, centre.Z))
            .Scale(stretch)
            .Move(new Vector3(over.Centre.X, floor, over.Centre.Z));

        // Gives each of several bones the slice of a piece that covers it.
        void Drape(Shape fitted, IReadOnlyList<int> bones, int axis)
        {
            var first = bones.Min(x => boxOf(x).Min[axis]);
            var last = bones.Max(x => boxOf(x).Max[axis]);
            foreach (var bone in bones)
            {
                var box = boxOf(bone);
                // The piece can be larger than the bones, so the end ones take what is left over.
                var slice = fitted.Slice(
                    axis,
                    box.Min[axis] <= first ? float.MinValue : box.Min[axis],
                    box.Max[axis] >= last ? float.MaxValue : box.Max[axis],
                    pingu.Limb.Faces[0].A.Uv);
                figure[bone] = slice.Faces.Count == 0 ? pingu.Limb.FitTo(box) : slice;
            }
        }

        // With nothing to put the head on, the trunk shows all of Pingu, looking forward.
        Drape(
            plan.Head == -1 ? Stand(whole, body.Bounds.Centre, trunk) : Stand(body, body.Bounds.Centre, trunk),
            plan.Torso, upright ? 1 : 0);

        if (plan.Head != -1)
        {
            var centre = upright ? head.Bounds.Centre with { X = body.Bounds.Centre.X } : head.Bounds.Centre;
            figure[plan.Head] = Stand(head, centre, boxOf(plan.Head));
        }

        foreach (var arm in plan.Arms)
        {
            var reach = Box.Around(arm.Select(boxOf));
            var side = reach.Centre.Z > trunk.Centre.Z ? 1 : 0;
            var axis = LongestAxis(reach.Size);
            var outward = reach.Centre[axis] >= trunk.Centre[axis];
            var wing = pingu.Wings[side].Rotate(PointWing(axis, outward));
            // As long as the arm, so that it follows the animations, but as thick as Pingu's.
            var half = wing.Bounds.Size * stretch / 2;
            var (min, max) = (reach.Centre - half, reach.Centre + half);
            min[axis] = reach.Min[axis];
            max[axis] = reach.Max[axis];
            Drape(wing.FitTo(new Box(min, max)), arm, axis);
        }
        Shape Limb(Box box)
        {
            Func<Vector3, Vector3> turn = LongestAxis(box.Size) switch
            {
                0 => StandUp,
                2 => PointWing(2, true),
                _ => v => v
            };
            return pingu.Limb.Rotate(turn).FitTo(box);
        }
        foreach (var bone in plan.Legs.Concat(plan.Other))
            figure[bone] = Limb(boxOf(bone));
        foreach (var bone in plan.Feet)
        {
            var box = boxOf(bone);
            var side = box.Centre.Z > trunk.Centre.Z ? 1 : 0;
            var foot = pingu.Feet[side].Rotate(StandUp);
            var sole = new Vector3(foot.Bounds.Centre.X, foot.Bounds.Max.Y, foot.Bounds.Centre.Z);
            foot = foot
                .Move(-sole)
                .Scale(stretch)
                .Move(new Vector3(box.Centre.X, box.Max.Y, box.Centre.Z));
            // The bone can be a whole leg, so show the rest of it above the foot.
            var ankle = box.Max with { Y = foot.Bounds.Centre.Y };
            figure[bone] = box.Size.Y > foot.Bounds.Size.Y * 2 ? Shape.Join(Limb(new Box(box.Min, ankle)), foot) : foot;
        }
        return (figure, new FitScale(uniform, stretch.X, stretch.Z));
    }

    /// <summary>Turns something lying on its front (head to +X) upright (head to -Y).</summary>
    internal static Vector3 StandUp(Vector3 v) => new(v.Y, -v.X, v.Z);

    /// <summary>Turns a wing, which hangs down in the source model, to point along an axis.</summary>
    internal static Func<Vector3, Vector3> PointWing(int axis, bool positive) => (axis, positive) switch
    {
        (0, true) => v => new Vector3(v.Y, -v.X, v.Z),
        (0, false) => v => new Vector3(-v.Y, v.X, v.Z),
        (2, true) => v => new Vector3(v.X, -v.Z, v.Y),
        (2, false) => v => new Vector3(v.X, v.Z, -v.Y),
        // An upright arm is wanted hanging whichever side of the trunk's centre it is on.
        _ => v => v
    };

    internal static int LongestAxis(Vector3 size) =>
        size.Y >= size.X && size.Y >= size.Z ? 1 : size.X >= size.Z ? 0 : 2;

    private static float Difference(Box a, Box b)
    {
        var d = Vector3.Abs(a.Min - b.Min) + Vector3.Abs(a.Max - b.Max);
        return d.X + d.Y + d.Z;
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
