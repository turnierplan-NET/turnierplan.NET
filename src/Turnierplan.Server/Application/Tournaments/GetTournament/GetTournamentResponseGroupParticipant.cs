namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseGroupParticipant
{
    public required long TeamId { get; init; }

    public required int Priority { get; init; }

    public required GetTournamentResponseTeamGroupStatistics Statistics { get; init; }
}
