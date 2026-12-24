using NootFit;

namespace NootBoss;

/// <summary>
/// Used to fit the G form 0x36, which NootFit now does itself. Kept so that scripts that run
/// NootBoss still work: it is the same as NootFit.
/// </summary>
public static class MorphFit
{
    public static int Run(string[] args) => FitCommand.Run(args);
}
