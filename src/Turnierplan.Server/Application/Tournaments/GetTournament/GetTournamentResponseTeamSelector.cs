namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseTeamSelector
{
    public required string Key { get; init; }

    public required string Localized { get; init; }
}
