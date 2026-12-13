namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseMatchTeamInfo
{
    public required GetTournamentResponseTeamSelector TeamSelector { get; init; }

    public required long? TeamId { get; init; }

    public required int? Score { get; init; }
}
