namespace NootRender;

/// <summary>The share, from 0 to 1, of a silhouette that is each of Pingu's colours.</summary>
public sealed record Score(double Black, double White, double Orange)
{
    /// <summary>What <c>[XMAS] Pingu/EM020.EMD</c> scores. The tests measure it again.</summary>
    public static readonly Score Reference = new(Black: 0.692, White: 0.120, Orange: 0.185);

    private const double BlackMargin = 0.15;
    private const double WhiteMargin = 0.10;
    private const double MinOrange = 0.03;

    public static Score Of(params Image[] images)
    {
        int total = 0, black = 0, white = 0, orange = 0;
        foreach (var pixel in images.SelectMany(x => x.Pixels))
        {
            if (pixel == 0)
                continue;

            total++;
            int r = (byte)(pixel >> 16), g = (byte)(pixel >> 8), b = (byte)pixel;
            var max = Math.Max(r, Math.Max(g, b));
            var chroma = max - Math.Min(r, Math.Min(g, b));
            if (max < 80)
                black++;
            else if (max >= 160 && chroma <= max / 4)
                white++;
            // Red is strongest, the colour is strong, and the hue is 15 to 50 degrees.
            else if (r == max && chroma >= max / 2 && (g - b) * 4 >= chroma && (g - b) * 6 <= chroma * 5)
                orange++;
        }
        return total == 0
            ? new Score(0, 0, 0)
            : new Score((double)black / total, (double)white / total, (double)orange / total);
    }

    /// <summary>The reasons this is not Pingu-like enough. Empty if it passes.</summary>
    public IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        if (Black < Reference.Black - BlackMargin)
            failures.Add(FormattableString.Invariant($"black is below {Reference.Black - BlackMargin:P1}"));
        if (White > Reference.White + WhiteMargin)
            failures.Add(FormattableString.Invariant($"white is above {Reference.White + WhiteMargin:P1}"));
        if (Orange < MinOrange)
            failures.Add(FormattableString.Invariant($"orange is below {MinOrange:P1}"));
        return failures;
    }
}
