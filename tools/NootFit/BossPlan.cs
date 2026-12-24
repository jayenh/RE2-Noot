namespace NootFit;

/// <summary>
/// Which bones of a boss carry which part of Pingu. There are few bosses, and their shapes are too
/// unusual to work this out from the mesh as <see cref="BodyPlan"/> does. Bones that are not
/// listed get a speck.
/// </summary>
/// <param name="Bones">The number of bones in the skeleton that the plan is for.</param>
/// <param name="Body">The bone that carries the whole of Pingu's body, so that it cannot come apart.</param>
public sealed record BossPlan(int Bones, int Body)
{
    /// <summary>The bone that carries the head, or -1 to put it on the body's bone.</summary>
    public int Head { get; init; } = -1;
    /// <summary>Pingu stands, instead of lying on his front as the dog does.</summary>
    public bool Upright { get; init; } = true;
    /// <summary>
    /// The boss always has its legs bent, so it is much lower in its animations than unposed. The
    /// height and floor are then taken from the animations.
    /// </summary>
    public bool Crouches { get; init; }
    /// <summary>Bones of each arm from the shoulder down. If there are none, the wings are on the body's bone.</summary>
    public int[][] Arms { get; init; } = [];
    /// <summary>Bones that carry a foot. If there are none, the feet are on the body's bone.</summary>
    public int[] Feet { get; init; } = [];
    /// <summary>Hips and other parts that are inside the body, and fill it out as it bends.</summary>
    public int[] Inner { get; init; } = [];
    /// <summary>
    /// The leg bones above the feet. Only their lower part is shown, as the thighs and knees of
    /// an upright Pingu are inside his body and would come through his belly.
    /// </summary>
    public int[] Shins { get; init; } = [];
    /// <summary>Legs of a boss that crouches, which stick out of the body, so are shown whole.</summary>
    public int[] Legs { get; init; } = [];
    /// <summary>Claws, which become wing tips.</summary>
    public int[] Claws { get; init; } = [];
    /// <summary>Claws at the bottom of a boss that has no feet, which become orange like feet.</summary>
    public int[] Toes { get; init; } = [];
    /// <summary>Tail bones, which become a row of bodies and do not count towards the height.</summary>
    public int[] Tail { get; init; } = [];
    /// <summary>Bones along a tentacle from its base. Pingu is at its tip, with a row of bodies behind him.</summary>
    public int[] Tentacle { get; init; } = [];

    private static readonly Dictionary<int, BossPlan> s_plans = new()
    {
        // G Embryo
        [0x27] = new(10, 2),
        // G Adult
        [0x28] = new(23, 1)
        {
            Head = 2, Crouches = true, Arms = [[5, 6, 7, 8], [9, 10, 11, 12]], Feet = [15, 17],
            Inner = [0], Legs = [13, 14, 16], Tail = [18, 19, 20, 21, 22]
        },
        // Tyrant 1
        [0x2A] = new(16, 8) { Head = 9, Arms = [[10, 11, 12], [13, 14, 15]], Feet = [3, 6], Shins = [2, 5] },
        // Tyrant 2, whose head is part of its chest
        [0x2B] = new(21, 5)
        {
            Arms = [[12, 13], [6, 7]], Feet = [20, 3], Inner = [0, 4], Shins = [2, 19],
            Claws = [8, 9, 10, 11, 14, 15, 16, 17]
        },
        // Tyrant 3, which is only an arm
        [0x2C] = new(6, 1) { Inner = [0], Toes = [2, 3, 4, 5] },
        // Birkin 1
        [0x30] = new(16, 2)
        {
            Head = 3, Arms = [[4, 5, 6], [7, 8, 9]], Feet = [12, 15], Inner = [0, 1], Shins = [11, 14]
        },
        // Birkin 2
        [0x31] = new(18, 2)
        {
            Head = 3, Arms = [[4, 5], [9, 10, 11]], Feet = [14, 17], Inner = [0, 1], Shins = [13, 16], Claws = [6, 7, 8]
        },
        // Birkin 4
        [0x33] = new(29, 2)
        {
            Head = 3, Arms = [[4, 5, 6], [7, 8, 9], [10, 11, 12, 13], [17, 18, 19]], Feet = [25, 28],
            Inner = [0, 1], Shins = [24, 27], Claws = [14, 15, 16, 20, 21, 22]
        },
        // Birkin 5, on all fours
        [0x34] = new(27, 10)
        {
            Head = 26, Upright = false, Crouches = true,
            Arms = [[15, 16, 17, 18, 19], [11, 12, 13, 14], [20, 21, 22], [23, 24, 25]],
            Feet = [4, 8], Inner = [0, 9], Legs = [1, 2, 3, 5, 6, 7]
        },
        // G5
        [0x36] = new(2, 0) { Upright = false },
        // G5 Tentacle
        [0x37] = new(4, 3) { Upright = false, Tentacle = [0, 1, 2] },
    };

    /// <summary>The plan for an enemy ID, or null if it is not a boss.</summary>
    public static BossPlan? For(int id) => s_plans.GetValueOrDefault(id);
}
