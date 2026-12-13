namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseRankingOverwrite
{
    public required long Id { get; init; }

    public required int PlacementRank { get; init; }

    public required bool HideRanking { get; init; }

    public required long? AssignTeamId { get; init; }
}
