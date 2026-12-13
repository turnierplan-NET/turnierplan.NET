namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseTeamStatistics
{
    public required int ScoreFor { get; init; }

    public required int ScoreAgainst { get; init; }

    public required int MatchesPlayed { get; init; }

    public required int MatchesWon { get; init; }

    public required int MatchesDrawn { get; init; }

    public required int MatchesLost { get; init; }
}
