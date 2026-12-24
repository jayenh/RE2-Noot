using System.Numerics;
using IntelOrca.Biohazard;
using IntelOrca.Biohazard.Model;

namespace NootFit;

/// <summary>
/// The Pingu mesh cut into body parts. As in the source it lies on its front: +X is
/// forward, +Y is down, and Z is sideways.
/// </summary>
public sealed class PinguModel
{
    public Shape Head { get; private set; }
    /// <summary>Bounds of the head without its beak.</summary>
    public Box Skull { get; }
    /// <summary>The body without its wings. It is black, with a smaller belly patch than in the source.</summary>
    public Shape Torso { get; private set; }
    /// <summary>The body without its belly patch, for extra parts of a boss.</summary>
    public Shape BlackBody { get; private set; }
    /// <summary>Wings and feet: the one on the -Z side, then the one on the +Z side.</summary>
    public Shape[] Wings { get; private set; }
    public Shape[] Feet { get; private set; }
    /// <summary>Body-coloured filler for limbs that Pingu does not have.</summary>
    public Shape Limb { get; private set; }
    /// <summary>A small body-coloured shape for the spare parts of a boss.</summary>
    public Shape Filler { get; }
    /// <summary>The speck that the source model puts on bones it does not use.</summary>
    public Shape Speck { get; }

    /// <summary>How far the belly patch reaches from the peak of the belly to the edges of its front.</summary>
    private const float BellyReach = 0.8f;

    /// <summary>The lowest V that is used for black on the body.</summary>
    private const float BodyBlack = 160;

    private PinguModel(Shape head, Shape body, Shape feet, Shape speck)
    {
        Head = head;
        Skull = head.Components().Select(x => x.Bounds).MaxBy(x => x.Volume);
        var pieces = body.Components();
        var torso = pieces.MaxBy(x => x.Bounds.Volume)!;
        Torso = ShrinkBelly(torso);
        BlackBody = torso.Recolour(uv => uv with { Y = MathF.Min(uv.Y, BodyBlack) });
        Wings = Sides(pieces.Where(x => x != torso));
        Feet = Sides(feet.Components());
        Limb = Shape.Ellipsoid(Wings[0].Faces[0]);
        Filler = Shape.Octahedron(Wings[0].Faces[0]);
        Speck = speck;
    }

    /// <summary>
    /// A copy with less detail, to fit a mesh size budget. The filler, which is mostly hidden,
    /// becomes ellipsoids of fewer segments. The visible pieces have their vertices merged.
    /// </summary>
    public PinguModel Reduced(Detail detail)
    {
        var copy = (PinguModel)MemberwiseClone();
        copy.Limb = copy.BlackBody = Shape.Ellipsoid(Limb.Faces[0], detail.Sides, detail.Rings);
        if (detail.Feet > 0)
            copy.Feet = [.. Feet.Select(x => x.Simplify(detail.Feet))];
        if (detail.Rest > 0)
        {
            copy.Head = Head.Simplify(detail.Rest);
            copy.Torso = Torso.Simplify(detail.Rest);
            copy.Wings = [.. Wings.Select(x => x.Simplify(detail.Rest))];
        }
        return copy;
    }

    public static PinguModel Read(string path)
    {
        var emd = Fitter.ReadEmd(path);
        var emr = emd.GetEmr(0);
        var parts = emd.Md1.ToBuilder().Parts;
        // Parts 0, 2 and 3 of the Pingu dog are the head, the body and the feet.
        if (parts.Count != 10 || emr.NumParts != 10)
            throw new FitException($"{path} is not the Pingu EM020.EMD: expected 10 bones and mesh parts.");

        Shape Part(int index)
        {
            var origin = emr.GetFinalPosition(index);
            return Shape.FromPart(parts[index], new Vector3(origin.x, origin.y, origin.z));
        }
        return new PinguModel(Part(0), Part(2), Part(3), Shape.FromPart(parts[1], Vector3.Zero));
    }

    /// <summary>
    /// Leaves white only around the peak of the belly, on the faces that point forward (down, as
    /// he lies on his front). The texture is in bands, so V alone chooses between black and white.
    /// </summary>
    private static Shape ShrinkBelly(Shape torso)
    {
        var edge = PinguTexture.Body.Bottom + 0.5f;
        var white = BodyBlack + (edge - BodyBlack) / (1 - BellyReach);
        var peak = torso.Faces.SelectMany(x => x.Corners).MaxBy(x => x.Position.Y).Position;

        bool IsFront(Face face)
        {
            var normal = Vector3.Abs(Vector3.Cross(
                face.B.Position - face.A.Position, face.C.Position - face.A.Position));
            return normal.Y > normal.X && normal.Y > normal.Z && face.Corners.Any(x => x.Position.Y > torso.Bounds.Centre.Y);
        }
        Corner Colour(Corner c, float v) => c with { Uv = new Vector2(c.Uv.X, v) };
        Corner Black(Corner c) => Colour(c, MathF.Min(c.Uv.Y, BodyBlack));

        // The source's triangles are not the same on both sides, which would make the patch
        // lopsided, so the front is made again as a fan around the peak.
        var front = torso.Faces.Where(IsFront).ToArray();
        var middle = front.SelectMany(x => x.Corners).First(x => x.Position == peak);
        var edges = front
            .SelectMany(x => new[] { (Start: x.A, End: x.B), (Start: x.B, End: x.C), (Start: x.C, End: x.A) })
            .ToArray();
        var inner = edges.Select(x => (x.End.Position, x.Start.Position)).ToHashSet();
        var fan = edges
            .Where(x => !inner.Contains((x.Start.Position, x.End.Position)))
            .Where(x => x.Start.Position != peak && x.End.Position != peak)
            .Select(x => front[0] with { A = Colour(middle, white), B = Black(x.Start), C = Black(x.End) });
        return new Shape(torso.Faces.Except(front)
            .Select(x => x with { A = Black(x.A), B = Black(x.B), C = Black(x.C) })
            .Concat(fan));
    }

    private static Shape[] Sides(IEnumerable<Shape> pieces)
    {
        var all = pieces.ToArray();
        var middle = Box.Around(all.Select(x => x.Bounds)).Centre.Z;
        var sides = all.ToLookup(x => x.Bounds.Centre.Z > middle);
        if (!sides.Contains(false) || !sides.Contains(true))
            throw new FitException("The Pingu model does not have two separate wings and feet.");
        return [Shape.Join([.. sides[false]]), Shape.Join([.. sides[true]])];
    }
}
