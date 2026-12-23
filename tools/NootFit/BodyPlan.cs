using System.Numerics;

namespace NootFit;

/// <summary>Which bones of a creature are its head, torso, arms and legs, judged by shape and position.</summary>
/// <param name="Head">The head bone, or -1 if none was recognised.</param>
/// <param name="Torso">Bones along the middle that share the body, largest first.</param>
/// <param name="Arms">Bones of each arm or wing.</param>
/// <param name="Legs">Leg bones other than feet.</param>
/// <param name="Other">Bones that are none of these but large enough to see, such as tails.</param>
public sealed record BodyPlan(
    int Head,
    IReadOnlyList<int> Torso,
    IReadOnlyList<IReadOnlyList<int>> Arms,
    IReadOnlyList<int> Legs,
    IReadOnlyList<int> Feet,
    IReadOnlyList<int> Other)
{
    /// <param name="parents">The parent of each bone, or -1 for a root.</param>
    /// <param name="boxes">Bounds of the mesh on each bone in the unposed figure, or null if it has none.</param>
    public static BodyPlan Create(IReadOnlyList<int> parents, IReadOnlyList<Box?> boxes)
    {
        var figure = Box.Around(boxes.OfType<Box>());
        var middle = boxes.OfType<Box>().MaxBy(x => x.Volume).Centre.Z;
        var visible = Enumerable.Range(0, parents.Count)
            .Where(i => boxes[i] is Box b && b.LongestSide > figure.LongestSide * 0.04f)
            .ToArray();
        if (visible.Length == 0)
            throw new FitException("The target has no visible mesh to fit Pingu to.");

        Box At(int bone) => boxes[bone]!.Value;
        bool IsCentral(int bone) => MathF.Abs(At(bone).Centre.Z - middle) < figure.Size.Z * 0.1f;
        bool IsUnder(int bone, int ancestor)
        {
            while (bone != -1 && bone != ancestor)
                bone = parents[bone];
            return bone == ancestor;
        }
        // Prefer whatever is highest and furthest forward, but not small parts like jaws.
        float HeadScore(int bone)
        {
            var place = (At(bone).Centre - figure.Min) / Vector3.Max(figure.Size, Vector3.One);
            return (place.X + 1 - place.Y) * MathF.Cbrt(At(bone).Volume);
        }

        var central = visible.Where(IsCentral).DefaultIfEmpty(visible.MaxBy(x => At(x).Volume)).ToArray();
        // The trunk is near the root. It is not always the largest part, as a head can have antlers.
        int Depth(int bone) => parents[bone] == -1 ? 0 : 1 + Depth(parents[bone]);
        var trunk = central
            .Where(x => At(x).Volume >= central.Max(i => At(i).Volume) * 0.25f)
            .MinBy(Depth);
        // A chest can also be high up and forward, but unlike a head it has limbs.
        bool HasLimbs(int bone) => visible.Any(x => !IsCentral(x) && IsUnder(x, bone));
        var head = central
            .Where(x => x != trunk && !HasLimbs(x))
            .OrderByDescending(HeadScore)
            .FirstOrDefault(-1);

        // Jaws, ears and tongues are left out: Pingu's head has its own.
        var rest = visible.Where(x => head == -1 || x == trunk || !IsUnder(x, head)).ToArray();
        var torso = rest
            .Where(x => central.Contains(x) && At(x).Volume >= At(trunk).Volume * 0.25f)
            .OrderByDescending(x => At(x).Volume)
            .ToArray();

        // A limb is a run of off-centre bones, named after the bone nearest the body.
        var limbs = rest.Except(central).GroupBy(bone =>
        {
            var first = bone;
            for (var i = bone; i != -1; i = parents[i])
            {
                if (boxes[i] != null && visible.Contains(i) && !IsCentral(i))
                    first = i;
            }
            return first;
        }).Select(x => x.ToArray()).ToArray();
        var legs = limbs
            .Where(x => x.Max(i => At(i).Max.Y) > figure.Max.Y - figure.Size.Y * 0.1f)
            .ToArray();
        // The lowest bone is a foot, unless it is a whole leg.
        var feet = legs
            .Select(x => (Leg: x, Foot: x.MaxBy(i => At(i).Max.Y)))
            .Where(x => x.Leg.Length > 1 || At(x.Foot).Size.Y < figure.Size.Y * 0.2f)
            .Select(x => x.Foot)
            .ToArray();

        return new BodyPlan(
            head,
            torso,
            limbs.Except(legs).ToArray(),
            legs.SelectMany(x => x).Except(feet).ToArray(),
            feet,
            rest.Intersect(central).Except(torso).ToArray());
    }
}
