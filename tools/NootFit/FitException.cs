namespace NootFit;

/// <summary>A problem with the input or a limit that was exceeded, with a message for the user.</summary>
public sealed class FitException(string message) : Exception(message);
