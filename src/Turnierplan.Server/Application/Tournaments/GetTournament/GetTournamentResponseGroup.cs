namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseGroup
{
    public required long Id { get; init; }

    public required char AlphabeticalId { get; init; }

    public required string DisplayName { get; init; }

    public required bool HasCustomDisplayName { get; init; }

    public required GetTournamentResponseGroupParticipant[] Participants { get; init; }
}
