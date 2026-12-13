using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Tournaments;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
using Turnierplan.Server.Infrastructure.Endpoints;
using Turnierplan.Server.Infrastructure.Localization;

namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed class GetTournamentEndpoint : EndpointBase<GetTournamentResponse>
{
    public GetTournamentEndpoint()
        : base(HttpMethod.Get, "/tournaments/{id}", PolicyNames.Default)
    {
    }

    public static async Task<IResult> HandleAsync(
        [FromRoute, Permission(typeof(Tournament), Permission.GenericRead)] PublicId id,
        [FromQuery] string languageCode,
        TurnierplanContext context,
        ResponseRolesStore responseRolesStore,
        LocalizationProvider localizationProvider,
        CancellationToken cancellationToken)
    {
        if (!localizationProvider.TryGetLocalization(languageCode, out var localization))
        {
            return Results.BadRequest("Unknown language code specified.");
        }

        var tournament = await context.Tournaments
            .Where(x => x.PublicId == id)
            .Include(t => t.Project).ThenInclude(p => p.Organization)
            .Include(t => t.Teams)
            .Include(t => t.Groups).ThenInclude(g => g.Participants)
            .Include(t => t.Matches)
            .Include(t => t.RankingOverwrites).ThenInclude(ro => ro.AssignTeam)
            .AsSplitQuery() // TODO: Include team links once implemented
            .FirstOrDefaultAsync(cancellationToken);

        if (tournament is null)
        {
            return Results.NotFound();
        }

        tournament.InitializeCore();
        tournament.CoreTournament.Compute();

        await responseRolesStore.AddRolesToResponseHeaderAsync(tournament, cancellationToken);

        // TODO: Add tournament planner roles to response header
        // var tournamentPlanners = tournament.Teams.Select(x => x.TeamLink)
        //     .WhereNotNull()
        //     .Select(x => x.ApplicationTeam.Application.TournamentPlanner)
        //     .Distinct();

        return Results.Ok(MapToResponseModel(tournament, localization));
    }

    private static GetTournamentResponse MapToResponseModel(Tournament tournament, ILocalization localization)
    {
        var teamIdLookup = tournament.Teams.ToDictionary(team => team.CoreTeam, team => team.Id);

        return new GetTournamentResponse
        {
            Id = tournament.PublicId,
            ProjectId = tournament.Project.PublicId,
            OrganizationId = tournament.Project.Organization.PublicId,
            Scope = ScopeIdentifier.Create(tournament),
            Name = tournament.Name,
            ProjectName = tournament.Project.Name,
            OrganizationName = tournament.Project.Organization.Name,
            VenueId = null, // TODO: Tournament can have an attached venue
            VenueName = null, // TODO: Tournament can have an attached venue
            Visibility = tournament.Visibility,
            PublicPageViews = 0, // TODO: Add public page views counter to tournament
            Teams =
            [
                ..tournament.Teams.Select(team => new GetTournamentResponseTeam
                {
                    Id = team.Id,
                    Name = team.Name,
                    OutOfCompetition = team.OutOfCompetition,
                    HasPaidEntryFee = team.EntryFeePaidAt is not null,
                    EntryFeePaidAt = team.EntryFeePaidAt,
                    Statistics = new GetTournamentResponseTeamStatistics
                    {
                        ScoreFor = team.CoreTeam.Statistics.ScoreFor,
                        ScoreAgainst = team.CoreTeam.Statistics.ScoreAgainst,
                        MatchesPlayed = team.CoreTeam.Statistics.MatchesPlayed,
                        MatchesWon = team.CoreTeam.Statistics.MatchesWon,
                        MatchesDrawn = team.CoreTeam.Statistics.MatchesDrawn,
                        MatchesLost = team.CoreTeam.Statistics.MatchesLost
                    },
                    Link = null // TODO: Implement once team link is added
                    // Link = team.TeamLink is null ? null : new GetTournamentResponseTeamLink
                    // {
                    //     TournamentPlannerId = team.TeamLink.ApplicationTeam.Application.TournamentPlanner.PublicId,
                    //     TournamentPlannerName = team.TeamLink.ApplicationTeam.Application.TournamentPlanner.Name,
                    //     TournamentClassName = team.TeamLink.ApplicationTeam.Class.Name,
                    //     ApplicationTeamId = team.TeamLink.ApplicationTeam.Id
                    // }
                }).OrderBy(x => x.Name)
            ],
            Groups =
            [
                ..tournament.Groups.Select(group =>
                {
                    return new GetTournamentResponseGroup
                    {
                        Id = group.Id,
                        AlphabeticalId = group.AlphabeticalId,
                        DisplayName = localization.LocalizeGroupName(group.CoreGroup),
                        HasCustomDisplayName = group.DisplayName is not null,
                        Participants =
                        [
                            .. group.Participants.Select(participant => new GetTournamentResponseGroupParticipant
                            {
                                TeamId = participant.Team.Id,
                                Priority = participant.Priority,
                                Statistics = new GetTournamentResponseTeamGroupStatistics
                                {
                                    Position = participant.CoreGroupParticipant.Statistics.Position,
                                    ScoreFor = participant.CoreGroupParticipant.Statistics.ScoreFor,
                                    ScoreAgainst = participant.CoreGroupParticipant.Statistics.ScoreAgainst,
                                    ScoreDifference = participant.CoreGroupParticipant.Statistics.ScoreDifference,
                                    MatchesPlayed = participant.CoreGroupParticipant.Statistics.MatchesPlayed,
                                    MatchesWon = participant.CoreGroupParticipant.Statistics.MatchesWon,
                                    MatchesDrawn = participant.CoreGroupParticipant.Statistics.MatchesDrawn,
                                    MatchesLost = participant.CoreGroupParticipant.Statistics.MatchesLost,
                                    Points = participant.CoreGroupParticipant.Statistics.Points
                                }
                            })
                        ]
                    };
                }).OrderBy(x => x.AlphabeticalId)
            ],
            Matches =
            [
                ..tournament.Matches.Select(match => new GetTournamentResponseMatch
                {
                    Id = match.Id,
                    Index = match.Index,
                    Court = match.Court,
                    Kickoff = match.Kickoff,
                    Type = DetermineMatchType(match),
                    FormattedType = localization.LocalizeMatchDisplayName(match.CoreMatch),
                    GroupId = match.Group?.Id,
                    FinalsRound = match.FinalsRound,
                    PlayoffPosition = match.PlayoffPosition,
                    TeamA = new GetTournamentResponseMatchTeamInfo
                    {
                        TeamSelector = new GetTournamentResponseTeamSelector
                        {
                            Key = match.TeamSelectorA,
                            Localized = localization.LocalizeTeamSelector(match.CoreMatch.TeamSelectorA)
                        },
                        TeamId = match.CoreMatch.TeamA is null ? null : teamIdLookup[match.CoreMatch.TeamA],
                        Score = match.ScoreA
                    },
                    TeamB = new GetTournamentResponseMatchTeamInfo
                    {
                        TeamSelector = new GetTournamentResponseTeamSelector
                        {
                            Key = match.TeamSelectorB,
                            Localized = localization.LocalizeTeamSelector(match.CoreMatch.TeamSelectorB)
                        },
                        TeamId = match.CoreMatch.TeamB is null ? null : teamIdLookup[match.CoreMatch.TeamB],
                        Score = match.ScoreB
                    },
                    State = DetermineMatchState(match),
                    OutcomeType = match.OutcomeType
                }).OrderBy(x => x.Index)
            ],
            RankingOverwrites =
            [
                ..tournament.RankingOverwrites.Select(rankingOverwrite => new GetTournamentResponseRankingOverwrite
                {
                    Id = rankingOverwrite.Id,
                    PlacementRank = rankingOverwrite.PlacementRank,
                    HideRanking = rankingOverwrite.HideRanking,
                    AssignTeamId = rankingOverwrite.AssignTeam?.Id
                }).OrderBy(x => x.PlacementRank)
            ],
            Rankings =
            [
                ..tournament.CoreTournament.Ranking.Select(rankingPosition => new GetTournamentResponseRanking
                {
                    PlacementRank = rankingPosition.Position,
                    Reason = rankingPosition.Reason,
                    IsDefined = rankingPosition.IsDefined,
                    TeamId = rankingPosition.Team is null ? null : teamIdLookup[rankingPosition.Team]
                }).OrderBy(x => x.PlacementRank)
            ],
            // MatchPlanConfiguration = new GetTournamentResponseMatchPlanConfiguration
            // {
            //     FirstMatchKickoff = source.MatchPlanConfiguration?.ScheduleConfig?.FirstMatchKickoff,
            //     GroupPhaseConfig = MapGroupRoundConfiguration(source.MatchPlanConfiguration?.GroupRoundConfig, source.MatchPlanConfiguration?.ScheduleConfig),
            //     PauseBetweenGroupAndFinalsPhase =
            //         source.MatchPlanConfiguration?.GroupRoundConfig is not null && source.MatchPlanConfiguration.FinalsRoundConfig is not null
            //             ? source.MatchPlanConfiguration.ScheduleConfig?.PauseBetweenGroupAndFinalsPhase
            //             : null,
            //     FinalsPhaseConfig = MapFinalsRoundConfiguration(source.MatchPlanConfiguration?.FinalsRoundConfig, source.MatchPlanConfiguration?.ScheduleConfig)
            // },
            // ComputationConfiguration = new GetTournamentResponseComputationConfiguration
            // {
            //     MatchWonPoints = source.ComputationConfiguration.MatchWonPoints,
            //     MatchDrawnPoints = source.ComputationConfiguration.MatchDrawnPoints,
            //     MatchLostPoints = source.ComputationConfiguration.MatchLostPoints,
            //     HigherScoreLoses = source.ComputationConfiguration.HigherScoreLoses,
            //     ComparisonModes = source.ComputationConfiguration.ComparisonModes.ToArray()
            // },
            // PresentationConfiguration = mapper.Map<GetTournamentResponsePresentationConfiguration>(source.PresentationConfiguration)
        };
    }

    // private static GroupPhaseConfigurationDto? MapGroupRoundConfiguration(GroupRoundConfig? groupRoundConfig, ScheduleConfig? scheduleConfig)
    // {
    //     if (groupRoundConfig is null)
    //     {
    //         return null;
    //     }
    //
    //     return new GroupPhaseConfigurationDto
    //     {
    //         Schedule = scheduleConfig is null ? null : new ScheduleConfigurationDto
    //         {
    //             PlayTime = scheduleConfig.GroupPhasePlayTime,
    //             PauseTime = scheduleConfig.GroupPhasePauseTime
    //         },
    //         NumberOfCourts = scheduleConfig?.GroupPhaseNumberOfCourts ?? 1,
    //         UseAlternatingOrder = groupRoundConfig.GroupMatchOrder == GroupMatchOrder.Alternating,
    //         NumberOfGroupRounds = groupRoundConfig.GroupPhaseRounds,
    //         AllowDifferentGroupsSimultaneously = scheduleConfig?.GroupPhaseAllowDifferentGroupsSimultaneously ?? true
    //     };
    // }
    //
    // private static FinalsPhaseConfigurationDto? MapFinalsRoundConfiguration(FinalsRoundConfig? finalsRoundConfig, ScheduleConfig? scheduleConfig)
    // {
    //     if (finalsRoundConfig is null)
    //     {
    //         return null;
    //     }
    //
    //     return new FinalsPhaseConfigurationDto
    //     {
    //         Schedule = scheduleConfig is null ? null : new ScheduleConfigurationDto
    //         {
    //             PlayTime = scheduleConfig.FinalsPhasePlayTime,
    //             PauseTime = scheduleConfig.FinalsPhasePauseTime
    //         },
    //         NumberOfCourts = scheduleConfig?.FinalsPhaseNumberOfCourts ?? 1,
    //         FirstFinalsRound = (int)finalsRoundConfig.FirstFinalsRoundOrder,
    //         ThirdPlacePlayoff = finalsRoundConfig.EnableThirdPlacePlayoff,
    //         AdditionalPlayoffs = (finalsRoundConfig.AdditionalPlayoffs ?? []).Select(x => new AdditionalPlayoffDto
    //         {
    //             PlayoffPosition = x.PlayoffPosition,
    //             TeamSelectorA = x.TeamSelectorA,
    //             TeamSelectorB = x.TeamSelectorB
    //         }).ToArray()
    //     };
    // }

    private static GetTournamentResponseMatchState DetermineMatchState(Match match)
    {
        if (match.CoreMatch.IsFinished)
        {
            return GetTournamentResponseMatchState.Finished;
        }

        return match.IsCurrentlyPlaying == true ? GetTournamentResponseMatchState.CurrentlyPlaying : GetTournamentResponseMatchState.NotStarted;
    }

    private static GetTournamentResponseMatchType DetermineMatchType(Match match)
    {
        if (match.CoreMatch.IsGroupMatch)
        {
            return GetTournamentResponseMatchType.GroupMatch;
        }

        switch (match.PlayoffPosition)
        {
            case 1:
                return GetTournamentResponseMatchType.Final;
            case 3:
                return GetTournamentResponseMatchType.ThirdPlacePlayoff;
            case not null:
                return GetTournamentResponseMatchType.AdditionalPlayoff;
        }

        if (match.FinalsRound is not null)
        {
            return GetTournamentResponseMatchType.NonFinalKnockout;
        }

        throw new InvalidOperationException($"Could not determine match type of match with id {match.Id}.");
    }
}
