namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseTeam
{
    public required long Id { get; init; }

    public required string Name { get; init; }

    public required bool OutOfCompetition { get; init; }

    public required bool HasPaidEntryFee { get; init; }

    public required DateTime? EntryFeePaidAt { get; init; }

    public required GetTournamentResponseTeamStatistics Statistics { get; init; }

    public required GetTournamentResponseTeamLink? Link { get; init; }
}
