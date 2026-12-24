using System.Numerics;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;

namespace NootFit;

/// <summary>Puts Pingu on the bones of a boss, as set out by its <see cref="BossPlan"/>.</summary>
public sealed class BossFit
{
    /// <summary>
    /// The most that a boss's width or depth is stretched beyond the scale of its height. The part
    /// that G5 morphs needs nearly this much to be covered, and with it an upright Pingu's body is
    /// still slightly taller than it is deep.
    /// </summary>
    public const float MaxWidthStretch = 1.6f;

    /// <summary>The same for the head, which looks flattened if it is stretched as far as the body.</summary>
    public const float MaxHeadStretch = Fitter.MaxWidthStretch;

    /// <summary>How much of the skull is sunk into the body when upright. The dog's overlaps by a third.</summary>
    private const float NeckOverlap = 0.2f;

    private readonly PinguModel _pingu;
    private readonly BossPlan _plan;
    private readonly Shape _body;
    private readonly Shape _head;
    private readonly Box _skull;
    private readonly Shape[] _wings;
    private readonly Shape[] _feet;
    private readonly Box _natural;

    public BossFit(PinguModel pingu, BossPlan plan)
    {
        _pingu = pingu;
        _plan = plan;
        Shape Pose(Shape piece) => plan.Upright ? piece.Rotate(Fitter.StandUp) : piece;
        _body = Pose(pingu.Torso);
        _wings = [.. pingu.Wings.Select(Pose)];
        _feet = [.. pingu.Feet.Select(Pose)];
        _head = pingu.Head;
        _skull = pingu.Skull;
        if (plan.Upright)
        {
            var neck = _skull.Centre with { Y = _skull.Max.Y - _skull.Size.Y * NeckOverlap };
            var move = _body.Bounds.Centre with { Y = _body.Bounds.Min.Y } - neck;
            _head = _head.Move(move);
            _skull = _skull.Offset(move);
        }
        _natural = Shape.Join([_body, _head, .. _wings, .. _feet]).Bounds;
    }

    /// <summary>Pingu's scale when he covers a box, as tall as it is.</summary>
    private Vector3 ScaleTo(Vector3 size)
    {
        var uniform = size.Y / _natural.Size.Y;
        float Widen(float wanted, float own) => Math.Clamp(wanted / (own * uniform), 1, MaxWidthStretch) * uniform;
        return new Vector3(Widen(size.X, _natural.Size.X), uniform, Widen(size.Z, _natural.Size.Z));
    }

    /// <summary>The head as it would be with the body's scale, but no wider than its own limit.</summary>
    private Shape HeadFor(Vector3 scale)
    {
        var limit = scale.Y * MaxHeadStretch;
        var narrow = Vector3.Min(scale, new Vector3(limit)) / scale;
        return _head.Move(-_skull.Centre).Scale(narrow).Move(_skull.Centre);
    }

    /// <param name="boxes">Bounds of the old mesh on each bone in the unposed figure.</param>
    /// <param name="size">The height, depth and width to cover.</param>
    /// <param name="crouch">How much lower the boss stands in its animations than unposed.</param>
    /// <returns>The shape for each visible bone, in the unposed figure.</returns>
    public (Dictionary<int, Shape>, FitScale) Assemble(IReadOnlyList<Box?> boxes, Vector3 size, float crouch)
    {
        Box At(int bone) => boxes[bone]
            ?? throw new FitException($"The boss has no mesh on bone {bone}, which Pingu needs.");

        var figure = new Dictionary<int, Shape>();
        var all = Box.Around(boxes.OfType<Box>());
        var core = Box.Around(boxes.Where((_, i) => !_plan.Tail.Contains(i)).OfType<Box>());
        var floor = core.Max.Y - crouch;
        size *= core.Size / all.Size;
        size.Y *= (core.Size.Y - crouch) / core.Size.Y;
        var scale = ScaleTo(size);

        // The point of Pingu that goes over the middle of the boss. Lying down, his head is far in
        // front of his body, so it is the head that has to be in the right place.
        var middle = _natural.Centre;
        var over = core.Centre;
        if (_plan.Head != -1)
        {
            middle = _plan.Upright ? _body.Bounds.Centre : _skull.Centre;
            over = _plan.Upright ? Box.Around([At(_plan.Body), At(_plan.Head)]).Centre : At(_plan.Head).Centre;
        }
        else if (_plan.Upright)
        {
            middle = _body.Bounds.Centre;
        }
        else if (_plan.Tentacle.Length != 0)
        {
            middle = _natural.Max;
            over = core.Max;
        }
        middle.Z = _body.Bounds.Centre.Z;
        over.Z = At(_plan.Body).Centre.Z;
        if (_plan.Tentacle.Length != 0)
            over.Z = core.Centre.Z;
        Shape Place(Shape piece) => piece
            .Move(-(middle with { Y = _natural.Max.Y }))
            .Scale(scale)
            .Move(over with { Y = floor });

        var body = Place(_body);
        var bounds = body.Bounds;
        var pieces = new List<Shape> { body };
        if (_plan.Head == -1)
        {
            pieces.Add(Place(HeadFor(scale)));
        }
        else
        {
            // The head turns on its own, so fill the neck behind it.
            var skull = _skull.Centre;
            var half = Vector3.Abs(skull - _body.Bounds.Centre) / 2 + _skull.Size * 0.3f;
            var neck = (skull + _body.Bounds.Centre) / 2;
            pieces.Add(Place(Fill(_pingu.BlackBody, new Box(neck - half, neck + half))));
            figure[_plan.Head] = Place(HeadFor(scale));
        }
        if (_plan.Arms.Length == 0)
            pieces.AddRange(_wings.Select(Place));
        if (_plan.Feet.Length == 0)
            pieces.AddRange(_feet.Select(Place));
        figure[_plan.Body] = Shape.Join([.. pieces]);

        // Move arms out to just inside the sides of the body, and down from beside the head to its shoulders.
        var reaches = _plan.Arms.Select(x => Box.Around(x.Select(At))).ToArray();
        var outward = reaches.Length == 0 ? 0 : MathF.Max(
            0, bounds.Size.Z * 0.42f - reaches.Min(x => MathF.Abs(x.Centre.Z - bounds.Centre.Z)));
        Vector3 Outward(Box box) => new(0, 0, box.Centre.Z > bounds.Centre.Z ? outward : -outward);
        foreach (var (arm, reach) in _plan.Arms.Zip(reaches))
        {
            var wing = _pingu.Wings[reach.Centre.Z > bounds.Centre.Z ? 1 : 0];
            var centre = reach.Centre + Outward(reach);
            var half = wing.Bounds.Size * scale / 2;
            var (min, max) = (centre - half, centre + half);
            min.Y = MathF.Max(reach.Min.Y, bounds.Min.Y);
            max.Y = reach.Max.Y;
            Drape(figure, wing.FitTo(new Box(min, max)), arm, At);
        }
        foreach (var claw in _plan.Claws)
            figure[claw] = Extra(Thicken(At(claw))).Move(Outward(At(claw)));
        foreach (var toe in _plan.Toes)
            figure[toe] = _pingu.Feet[0].FitTo(Thicken(At(toe)));

        foreach (var bone in _plan.Feet)
        {
            // As far apart as Pingu's own, at the bottom of the leg.
            var box = At(bone);
            var side = box.Centre.Z > bounds.Centre.Z ? 1 : 0;
            var foot = _pingu.Feet[side].Rotate(Fitter.StandUp).Scale(scale);
            var apart = MathF.Abs(_pingu.Feet[side].Bounds.Centre.Z - _pingu.Torso.Bounds.Centre.Z) * scale.Z;
            var sole = foot.Bounds.Centre with { Y = foot.Bounds.Max.Y };
            var z = MathF.Max(apart, MathF.Abs(box.Centre.Z - bounds.Centre.Z));
            figure[bone] = foot.Move(new Vector3(
                box.Centre.X, box.Max.Y, bounds.Centre.Z + (side == 1 ? z : -z)) - sole);
        }

        // Slightly smaller than the old parts, so that they do not come through the belly.
        static Box Shrink(Box box) => new(box.Centre - box.Size * 0.35f, box.Centre + box.Size * 0.35f);
        foreach (var bone in _plan.Inner)
            figure[bone] = Fill(_pingu.BlackBody, Shrink(At(bone)));
        foreach (var bone in _plan.Shins)
        {
            var box = At(bone);
            figure[bone] = Fill(_pingu.BlackBody, Shrink(box with { Min = box.Min with { Y = box.Max.Y - box.Size.Y * 0.4f } }));
        }
        foreach (var bone in _plan.Legs.Concat(_plan.Tail))
            figure[bone] = Fill(_pingu.BlackBody, Lengthen(At(bone)));
        AddTentacle(figure, boxes, core with { Min = core.Min with { X = bounds.Min.X }, Max = core.Max with { X = bounds.Max.X } });
        return (figure, new FitScale(scale.Y, scale.X, scale.Z));
    }

    /// <summary>Fills a tentacle, whose mesh is all on its first bone, with a row of bodies.</summary>
    /// <param name="body">The length of Pingu's body, and the height and width of the tentacle.</param>
    private void AddTentacle(Dictionary<int, Shape> figure, IReadOnlyList<Box?> boxes, Box body)
    {
        for (var i = 0; i < _plan.Tentacle.Length; i++)
        {
            var bone = _plan.Tentacle[i];
            var next = i + 1 < _plan.Tentacle.Length ? _plan.Tentacle[i + 1] : _plan.Body;
            // These bones only have a speck, which is at the joint.
            var start = i == 0 ? boxes[bone]!.Value.Min.X : boxes[bone]!.Value.Centre.X;
            var end = boxes[next]!.Value.Centre.X;
            var count = Math.Max(1, (int)MathF.Round((end - start) / body.Size.X));
            var step = (end - start) / count;
            figure[bone] = Shape.Join([.. Enumerable.Range(0, count).Select(n => Fill(_pingu.BlackBody, Lengthen(new Box(
                body.Min with { X = start + n * step }, body.Max with { X = start + (n + 1) * step }))))]);
        }
    }

    /// <summary>
    /// The mesh for a spare part that the game swaps in. One as big as the body, such as the part
    /// that G5 morphs, is all of Pingu, as it is seen instead of the body. Others are an octahedron
    /// of the old part's size, to keep the mesh small.
    /// </summary>
    public Shape Spare(Box box, Box body)
    {
        if (box.LongestSide < body.LongestSide * 0.02f)
            return _pingu.Speck;
        if (box.Volume < body.Volume)
            return _pingu.Filler.FitTo(box);
        var scale = ScaleTo(box.Size);
        return Shape.Join([_body, HeadFor(scale), .. _wings, .. _feet])
            .Move(-(_natural.Centre with { Y = _natural.Max.Y }))
            .Scale(scale)
            .Move(box.Centre with { Y = box.Max.Y });
    }

    /// <summary>
    /// Converts to a part, merging vertices of the feet and the back of the head if there are too
    /// many. The face, body and wings are kept as they are.
    /// </summary>
    /// <param name="padding">Where to put the reserved vertices, or null for the first corner.</param>
    public Md1.Builder.Part ToPart(Shape shape, int reserved, Vector3? padding = null)
    {
        var part = shape.ToPart(reserved, padding);
        if (part.Positions.Count <= Fitter.MaxPartVertices)
            return part;

        var (smooth, plain) = Split(shape);
        var size = shape.Bounds.LongestSide;
        for (var cell = 0.01f; cell < 0.5f; cell *= 1.05f)
        {
            part = Shape.Join([plain, .. smooth.Select(x => x.Merge(size * cell))]).ToPart(reserved, padding);
            if (part.Positions.Count <= Fitter.MaxPartVertices)
                return part;
        }
        throw new FitException($"There is no room for Pingu after {reserved} reserved vertices.");
    }

    /// <summary>Separates the round pieces, which have most of the vertices, from the plain ones.</summary>
    private static (Shape[] Smooth, Shape Plain) Split(Shape shape)
    {
        var pieces = shape.Components().ToLookup(x => x.Faces.Count > 100);
        return ([.. pieces[true]], Shape.Join([.. pieces[false]]));
    }

    private Shape Extra(Box box)
    {
        var axis = Fitter.LongestAxis(box.Size);
        var others = box.Size;
        others[axis] = 0;
        return box.Size[axis] > others.Length() * 1.5f
            ? _pingu.Wings[box.Centre.Z > 0 ? 1 : 0].Rotate(Fitter.PointWing(axis, true)).FitTo(box)
            : Fill(_pingu.BlackBody, box);
    }

    /// <summary>Fits something that lies along X to a box, turned to lie along its longest side.</summary>
    private static Shape Fill(Shape piece, Box box) => piece.Rotate(Fitter.LongestAxis(box.Size) switch
    {
        1 => Fitter.StandUp,
        2 => v => new Vector3(v.Z, v.Y, -v.X),
        _ => v => v
    }).FitTo(box);

    /// <summary>Makes a thin box, such as that of a claw, at least a third as thick as it is long.</summary>
    private static Box Thicken(Box box)
    {
        var half = Vector3.Max(box.Size, new Vector3(box.LongestSide / 3)) / 2;
        return new Box(box.Centre - half, box.Centre + half);
    }

    /// <summary>Makes a box longer at both ends, so that a row of them has no gaps when it bends.</summary>
    private static Box Lengthen(Box box)
    {
        var by = Vector3.Zero;
        var axis = Fitter.LongestAxis(box.Size);
        by[axis] = box.Size[axis] * 0.2f;
        return new Box(box.Min - by, box.Max + by);
    }

    /// <summary>Shares a hanging wing out between the bones of an arm. The slices overlap, so that bent joints have no gaps.</summary>
    private void Drape(Dictionary<int, Shape> figure, Shape wing, int[] arm, Func<int, Box> boxOf)
    {
        var (top, bottom) = (wing.Bounds.Min.Y, wing.Bounds.Max.Y);
        var overlap = (bottom - top) * 0.1f;
        for (var i = 0; i < arm.Length; i++)
        {
            var box = boxOf(arm[i]);
            var from = i == 0 ? float.MinValue : Math.Clamp(box.Min.Y, top, bottom - overlap) - overlap;
            var to = i == arm.Length - 1 ? float.MaxValue : Math.Clamp(box.Max.Y, top + overlap, bottom) + overlap;
            figure[arm[i]] = wing.Slice(1, from, to, _pingu.Limb.Faces[0].A.Uv);
        }
    }

    /// <summary>
    /// How much lower the root is in the animations (the median of the main set) than unposed.
    /// </summary>
    public static float Crouch(EmdFile target, float root)
    {
        var frames = target.GetEmr(0).KeyFrames;
        var edd = (Edd1)target.GetEdd(0);
        var heights = Enumerable.Range(0, edd.AnimationCount)
            .SelectMany(x => edd.GetFrames(x).ToArray())
            .Where(x => x.Index < frames.Length)
            .Select(x => (float)frames[x.Index].Offset.y)
            .Order()
            .ToArray();
        return heights.Length == 0 ? 0 : MathF.Max(0, heights[heights.Length / 2] - root);
    }
}
