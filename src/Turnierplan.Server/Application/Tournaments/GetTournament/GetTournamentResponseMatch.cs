using Turnierplan.Core;

namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed record GetTournamentResponseMatch
{
    public required long Id { get; init; }

    public required int Index { get; init; }

    public required short Court { get; init; }

    public required DateTime? Kickoff { get; init; }

    public required GetTournamentResponseMatchType Type { get; init; }

    public required string FormattedType { get; init; }

    public required long? GroupId { get; init; }

    public required int? FinalsRound { get; init; }

    public required int? PlayoffPosition { get; init; }

    public required GetTournamentResponseMatchTeamInfo TeamA { get; init; }

    public required GetTournamentResponseMatchTeamInfo TeamB { get; init; }

    public required GetTournamentResponseMatchState State { get; init; }

    public required MatchOutcomeType? OutcomeType { get; init; }
}
