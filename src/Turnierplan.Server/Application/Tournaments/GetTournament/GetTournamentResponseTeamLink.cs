using Turnierplan.Server.Domain;

namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseTeamLink
{
    public required PublicId TournamentPlannerId { get; init; }

    public required string TournamentPlannerName { get; init; }

    public required string TournamentClassName { get; init; }

    public required long ApplicationTeamId { get; init; }
}
