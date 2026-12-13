using Turnierplan.Core;

namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseRanking
{
    public required int PlacementRank { get; init; }

    public required RankingReason Reason { get; init; }

    public required bool IsDefined { get; init; }

    public required long? TeamId { get; init; }
}
