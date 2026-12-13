namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseGroupParticipant
{
    public required int TeamId { get; init; }

    public required int Priority { get; init; }

    public required GetTournamentResponseTeamGroupStatistics Statistics { get; init; }
}
