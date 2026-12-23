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
    public Shape Head { get; }
    /// <summary>Bounds of the head without its beak.</summary>
    public Box Skull { get; }
    public Shape Torso { get; }
    /// <summary>Wings and feet: the one on the -Z side, then the one on the +Z side.</summary>
    public Shape[] Wings { get; }
    public Shape[] Feet { get; }
    /// <summary>Body-coloured filler for limbs that Pingu does not have.</summary>
    public Shape Limb { get; }
    /// <summary>The speck that the source model puts on bones it does not use.</summary>
    public Shape Speck { get; }

    private PinguModel(Shape head, Shape body, Shape feet, Shape speck)
    {
        Head = head;
        Skull = head.Components().Select(x => x.Bounds).MaxBy(x => x.Volume);
        var pieces = body.Components();
        Torso = pieces.MaxBy(x => x.Bounds.Volume)!;
        Wings = Sides(pieces.Where(x => x != Torso));
        Feet = Sides(feet.Components());
        Limb = Shape.Ellipsoid(Wings[0].Faces[0]);
        Speck = speck;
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
