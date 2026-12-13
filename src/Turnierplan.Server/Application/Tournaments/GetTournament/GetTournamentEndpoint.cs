using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Tournaments;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
using Turnierplan.Server.Infrastructure.Endpoints;

namespace Turnierplan.Server.Application.Tournaments.GetTournament;

internal sealed class GetTournamentEndpoint : EndpointBase<GetTournamentResponse>
{
    public GetTournamentEndpoint()
        : base(HttpMethod.Get, "/tournaments/{id}", PolicyNames.Default)
    {
    }

    public static async Task<IResult> HandleAsync(
        [FromRoute, Permission(typeof(Tournament), Permission.GenericRead)] PublicId id,
        TurnierplanContext context,
        ResponseRolesStore responseRolesStore,
        CancellationToken cancellationToken)
    {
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

        await responseRolesStore.AddRolesToResponseHeaderAsync(tournament, cancellationToken);

        // TODO: Add tournament planner roles to response header
        // var tournamentPlanners = tournament.Teams.Select(x => x.TeamLink)
        //     .WhereNotNull()
        //     .Select(x => x.ApplicationTeam.Application.TournamentPlanner)
        //     .Distinct();

        return Results.Ok(MapToResponseModel(tournament));
    }

    private static GetTournamentResponse MapToResponseModel(Tournament tournament)
    {
        return new GetTournamentResponse
        {
            Id = tournament.PublicId,
            ProjectId = tournament.Project.PublicId,
            OrganizationId = tournament.Project.Organization.PublicId,
            Scope = ScopeIdentifier.Create(tournament),
            VenueId = null, // TODO: Tournament can have an attached venue
            Name = tournament.Name,
            Visibility = tournament.Visibility,
            PublicPageViews = 0, // TODO: Add public page views counter to tournament
            Teams = tournament.Teams.Select(team =>
            {
                return new GetTournamentResponseTeam
                {
                    Id = team.Id,
                    Name = team.Name,
                    OutOfCompetition = team.OutOfCompetition,
                    HasPaidEntryFee = team.EntryFeePaidAt is not null,
                    EntryFeePaidAt = team.EntryFeePaidAt,
                    Statistics = new GetTournamentResponseTeamStatistics
                    {
                        ScoreFor = team.Statistics.ScoreFor,
                        ScoreAgainst = team.Statistics.ScoreAgainst,
                        MatchesPlayed = team.Statistics.MatchesPlayed,
                        MatchesWon = team.Statistics.MatchesWon,
                        MatchesDrawn = team.Statistics.MatchesDrawn,
                        MatchesLost = team.Statistics.MatchesLost
                    },
                    Link = team.TeamLink is null ? null : new GetTournamentResponseTeamLink
                    {
                        TournamentPlannerId = team.TeamLink.ApplicationTeam.Application.TournamentPlanner.PublicId,
                        TournamentPlannerName = team.TeamLink.ApplicationTeam.Application.TournamentPlanner.Name,
                        TournamentClassName = team.TeamLink.ApplicationTeam.Class.Name,
                        ApplicationTeamId = team.TeamLink.ApplicationTeam.Id
                    }
                };
            }).OrderBy(x => x.Name).ToArray(),
            Groups = tournament.Groups.Select(group =>
            {
                return new GetTournamentResponseGroup
                {
                    Id = group.Id,
                    AlphabeticalId = group.AlphabeticalId,
                    DisplayName = context.Localization.LocalizeGroupName(group),
                    HasCustomDisplayName = group.DisplayName is not null,
                    Participants = group.Participants.Select(participant =>
                    {
                        return new GetTournamentResponseGroupParticipant
                        {
                            TeamId = participant.Team.Id,
                            Priority = participant.Priority,
                            Statistics = new GetTournamentResponseTeamGroupStatistics
                            {
                                Position = participant.Statistics.Position,
                                ScoreFor = participant.Statistics.ScoreFor,
                                ScoreAgainst = participant.Statistics.ScoreAgainst,
                                ScoreDifference = participant.Statistics.ScoreDifference,
                                MatchesPlayed = participant.Statistics.MatchesPlayed,
                                MatchesWon = participant.Statistics.MatchesWon,
                                MatchesDrawn = participant.Statistics.MatchesDrawn,
                                MatchesLost = participant.Statistics.MatchesLost,
                                Points = participant.Statistics.Points
                            }
                        };
                    }).ToArray()
                };
            }).OrderBy(x => x.AlphabeticalId).ToArray(),
            Matches = tournament.Matches.Select(match =>
            {
                return new GetTournamentResponseMatch
                {
                    Id = match.Id,
                    Index = match.Index,
                    Court = match.Court,
                    Kickoff = match.Kickoff,
                    Type = DetermineMatchType(match),
                    FormattedType = context.Localization.LocalizeMatchDisplayName(match),
                    GroupId = match.Group?.Id,
                    FinalsRound = match.FinalsRound,
                    PlayoffPosition = match.PlayoffPosition,
                    TeamA = new GetTournamentResponseMatchTeamInfo
                    {
                        TeamSelector = new GetTournamentResponseTeamSelector
                        {
                            Key = TeamSelectorConverter.ConvertTeamSelectorToString(match.TeamSelectorA),
                            Localized = context.Localization.LocalizeTeamSelector(match.TeamSelectorA, tournament)
                        },
                        TeamId = match.TeamA?.Id,
                        Score = match.ScoreA
                    },
                    TeamB = new GetTournamentResponseMatchTeamInfo
                    {
                        TeamSelector = new GetTournamentResponseTeamSelector
                        {
                            Key = TeamSelectorConverter.ConvertTeamSelectorToString(match.TeamSelectorB),
                            Localized = context.Localization.LocalizeTeamSelector(match.TeamSelectorB, tournament)
                        },
                        TeamId = match.TeamB?.Id,
                        Score = match.ScoreB
                    },
                    State = DetermineMatchState(match),
                    OutcomeType = match.OutcomeType
                };
            }).OrderBy(x => x.Index).ToArray(),
            RankingOverwrites = tournament.RankingOverwrites.Select(rankingOverwrite =>
            {
                return new GetTournamentResponseRankingOverwrite
                {
                    Id = rankingOverwrite.Id,
                    PlacementRank = rankingOverwrite.PlacementRank,
                    HideRanking = rankingOverwrite.HideRanking,
                    AssignTeamId = rankingOverwrite.AssignTeam?.Id
                };
            }).ToArray(),
            Rankings = tournament.Ranking.Select(rankingPosition =>
            {
                return new GetTournamentResponseRanking
                {
                    PlacementRank = rankingPosition.Position,
                    Reason = rankingPosition.Reason,
                    IsDefined = rankingPosition.IsDefined,
                    TeamId = rankingPosition.Team?.Id
                };
            }).ToArray(),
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
        if (match.IsFinished)
        {
            return GetTournamentResponseMatchState.Finished;
        }

        return match.IsCurrentlyPlaying == true ? GetTournamentResponseMatchState.CurrentlyPlaying : GetTournamentResponseMatchState.NotStarted;
    }

    private static GetTournamentResponseMatchType DetermineMatchType(Match source)
    {
        if (source.IsGroupMatch)
        {
            return GetTournamentResponseMatchType.GroupMatch;
        }

        switch (source.PlayoffPosition)
        {
            case 1:
                return GetTournamentResponseMatchType.Final;
            case 3:
                return GetTournamentResponseMatchType.ThirdPlacePlayoff;
            case not null:
                return GetTournamentResponseMatchType.AdditionalPlayoff;
        }

        if (source.FinalsRound is not null)
        {
            return GetTournamentResponseMatchType.NonFinalKnockout;
        }

        throw new InvalidOperationException($"Could not determine match type of match with id {source.Id}.");
    }
}
