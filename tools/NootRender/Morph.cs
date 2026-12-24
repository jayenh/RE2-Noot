using IntelOrca.Biohazard.Model;

namespace NootRender;

/// <summary>
/// The morph section of an EMD with one morph group, such as the G form 0x36. Each of its sets
/// holds new positions for the first vertices of a spare mesh part, which the game swaps in for
/// the body. It also holds new offsets for the first bones.
/// </summary>
public sealed class Morph
{
    private readonly byte[] _data;
    private readonly int _skeleton;
    private readonly int _skeletonLength;
    private readonly int _offset;
    private readonly int _setLength;

    /// <summary>The number of sets of positions.</summary>
    public int Count { get; }

    public Morph(EmdFile emd)
    {
        _data = emd.GetMorph(0).Data.ToArray();
        // MorphData misreads the header of the group, so it is read here.
        _skeleton = BitConverter.ToInt32(_data, 4);
        _skeletonLength = BitConverter.ToInt32(_data, 8);
        _offset = BitConverter.ToInt32(_data, 12);
        _setLength = BitConverter.ToInt32(_data, 16);
        Count = BitConverter.ToInt32(_data, 20) + 1;
    }

    /// <summary>
    /// Puts the given part, morphed to a set, in place of the body, and returns the bone
    /// offsets that go with it.
    /// </summary>
    public IReadOnlyList<Md1.Vector> Apply(EmdFile emd, int part, int set)
    {
        Md1.Vector At(int offset) => new(
            BitConverter.ToInt16(_data, offset),
            BitConverter.ToInt16(_data, offset + 2),
            BitConverter.ToInt16(_data, offset + 4));

        var mesh = emd.Md1.ToBuilder();
        var body = mesh.Parts[part];
        for (var i = 0; i < _setLength / 6; i++)
            body.Positions[i] = At(_offset + set * _setLength + i * 6);
        mesh.Parts[0] = body;
        emd.Md1 = mesh.ToMesh();
        return Enumerable.Range(0, _skeletonLength / 6).Select(i => At(_skeleton + i * 6)).ToArray();
    }
}
