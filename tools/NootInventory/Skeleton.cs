namespace NootInventory;

/// <summary>A bone hierarchy: entry i is the parent of bone i, or -1 for a root.</summary>
public sealed class Skeleton : IEquatable<Skeleton>
{
    public IReadOnlyList<int> Parents { get; }
    public int BoneCount => Parents.Count;

    public Skeleton(IEnumerable<int> parents) => Parents = parents.ToArray();

    /// <summary>Builds a skeleton from each bone's child list, as stored in an EMR.</summary>
    public static Skeleton FromChildren(IReadOnlyList<IReadOnlyList<int>> children)
    {
        var parents = Enumerable.Repeat(-1, children.Count).ToArray();
        for (var parent = 0; parent < children.Count; parent++)
        {
            foreach (var child in children[parent])
            {
                if (child < 0 || child >= children.Count || parents[child] != -1)
                    throw new InvalidDataException($"Bone {parent} has an invalid child {child}.");
                parents[child] = parent;
            }
        }
        return new Skeleton(parents);
    }

    public bool Equals(Skeleton? other) => other != null && Parents.SequenceEqual(other.Parents);
    public override bool Equals(object? obj) => Equals(obj as Skeleton);
    public override int GetHashCode() => Parents.Aggregate(BoneCount, HashCode.Combine);

    /// <summary>Groups IDs with identical skeletons, ordered by each group's lowest ID.</summary>
    public static IReadOnlyList<SkeletonGroup> Group(IEnumerable<(int Id, Skeleton Skeleton)> items) =>
        items
            .OrderBy(x => x.Id)
            .GroupBy(x => x.Skeleton, x => x.Id)
            .Select((g, i) => new SkeletonGroup($"G{i + 1:00}", g.Key, g.ToArray()))
            .ToArray();
}

public sealed record SkeletonGroup(string Name, Skeleton Skeleton, IReadOnlyList<int> Ids);
