namespace Turnierplan.Core;

public sealed class TournamentException : Exception
{
    internal TournamentException(string? message)
        : base(message)
    {
    }
}
