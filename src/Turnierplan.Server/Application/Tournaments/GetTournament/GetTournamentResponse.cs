using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Tournaments;

namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed class GetTournamentResponse
{
    public required PublicId Id { get; init; }

    public required PublicId ProjectId { get; init; }

    public required PublicId OrganizationId { get; init; }

    public required string Scope { get; init; }

    public required string Name { get; init; }

    public required string ProjectName { get; init; }

    public required string OrganizationName { get; init; }

    public required PublicId? VenueId { get; init; }

    public required string? VenueName { get; init; }

    public required Visibility Visibility { get; init; }

    public required int PublicPageViews { get; init; }

    public required GetTournamentResponseTeam[] Teams { get; init; }

    public required GetTournamentResponseGroup[] Groups { get; init; }

    public required GetTournamentResponseMatch[] Matches { get; init; }

    public required GetTournamentResponseRankingOverwrite[] RankingOverwrites { get; init; }

    public required GetTournamentResponseRanking[] Rankings { get; init; }

    // TODO: Add the ones below once required

    // public required MatchPlanConfigurationDto MatchPlanConfiguration { get; init; }

    // public required ComputationConfigurationDto ComputationConfiguration { get; init; }

    // public required PresentationConfigurationDto PresentationConfiguration { get; init; }
}
