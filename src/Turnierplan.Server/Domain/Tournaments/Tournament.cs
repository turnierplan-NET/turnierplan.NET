using System.Text.RegularExpressions;
using Turnierplan.Core.TeamSelectors;
using Turnierplan.Server.Domain.Projects;

namespace Turnierplan.Server.Domain.Tournaments;

internal sealed partial class Tournament : EntityBase<long>, IEntityWithPublicId
{
    public Tournament(string name)
    {
        Id = 0;
        PublicId = new PublicId();
        CreatedAt = DateTime.UtcNow;
        Name = name;
    }

    public Tournament(long id, PublicId publicId, DateTime createdAt, string name)
    {
        Id = id;
        PublicId = publicId;
        CreatedAt = createdAt;
        Name = name;
    }

    public override long Id { get; protected set; }

    [InheritPermissions]
    public Project Project { get; private set; } = null!;

    public PublicId PublicId { get; }

    public DateTime CreatedAt { get; }

    public string Name { get; set; }

    public Visibility Visibility { get; set; }

    public bool IsPublic => Visibility is Visibility.Public;

    public List<Team> Teams { get; set; } = [];

    public List<Group> Groups { get; set; } = [];

    public List<Match> Matches { get; set; } = [];

    public List<RankingOverwrite> RankingOverwrites { get; set; } = [];

    public Core.Tournament CoreTournament
    {
        get => field ?? throw new TurnierplanDomainException($"Call '{nameof(InitializeCore)}()' first before accessing '{nameof(CoreTournament)}'.");
        private set;
    }

    public void InitializeCore()
    {
        CoreTournament = new Core.Tournament(Name);

        foreach (var team in Teams)
        {
            team.CoreTeam = CoreTournament.AddTeam(team.Name);
        }

        foreach (var group in Groups)
        {
            group.CoreGroup = CoreTournament.AddGroup(group.AlphabeticalId, group.DisplayName);

            foreach (var participant in group.Participants.OrderBy(x => x.OrderIndex))
            {
                participant.CoreGroupParticipant = CoreTournament.AddGroupParticipant(participant.Group.CoreGroup, participant.Team.CoreTeam, participant.Priority);
            }
        }

        foreach (var match in Matches.OrderBy(x => x.Index))
        {
            var teamSelectorA = ParseTeamSelector(match.TeamSelectorA);
            var teamSelectorB = ParseTeamSelector(match.TeamSelectorB);

            if (match.Group is null)
            {
                match.CoreMatch = CoreTournament.AddMatch(match.Index, teamSelectorA, teamSelectorB, match.FinalsRound, match.PlayoffPosition);
            }
            else
            {
                match.CoreMatch = CoreTournament.AddMatch(match.Index, teamSelectorA, teamSelectorB, match.Group.CoreGroup);
            }

            if (match is { IsCurrentlyPlaying: not null, ScoreA: not null, ScoreB: not null, OutcomeType: not null })
            {
                match.CoreMatch.SetOutcome(match.IsCurrentlyPlaying.Value, match.ScoreA.Value, match.ScoreB.Value, match.OutcomeType.Value);
            }
        }

        foreach (var rankingOverwrite in RankingOverwrites)
        {
            if (rankingOverwrite.AssignTeam is null)
            {
                rankingOverwrite.CoreRankingOverwrite = CoreTournament.AddRankingOverwrite(rankingOverwrite.PlacementRank, rankingOverwrite.HideRanking);
            }
            else
            {
                rankingOverwrite.CoreRankingOverwrite = CoreTournament.AddRankingOverwrite(rankingOverwrite.PlacementRank, rankingOverwrite.AssignTeam.CoreTeam);
            }
        }
    }

    private TeamSelectorBase ParseTeamSelector(string input)
    {
        if (input.Length == 0)
        {
            throw new TurnierplanDomainException("Invalid team selector string.");
        }

        System.Text.RegularExpressions.Match match;
        int targetGroupId;

        switch (input[0])
        {
            case 'G':
                match = GroupDefinitionSelectorPattern().Match(input);

                if (match.Success
                    && int.TryParse(match.Groups["TargetGroupId"].Value, out targetGroupId)
                    && int.TryParse(match.Groups["TargetTeamIndex"].Value, out var targetTeamIndex))
                {
                    var targetGroup = Groups.FirstOrDefault(t => t.Id == targetGroupId)
                        ?? throw new TurnierplanDomainException($"The target group with id '{targetGroupId}' does not exist.");

                    return new GroupDefinitionTeamSelector(targetGroup.CoreGroup, targetTeamIndex);
                }

                break;
            case 'N':
                match = GroupResultsNthRankedSelectorPattern().Match(input);

                if (match.Success
                    && int.TryParse(match.Groups["OrdinalNumber"].Value, out var ordinalNumber)
                    && int.TryParse(match.Groups["PlacementRank"].Value, out var placementRank))
                {
                    var targetGroupIds = match.Groups["TargetGroupIds"].Value.Split(',');
                    var targetGroups = new Core.Group[targetGroupIds.Length];
                    var isInvalid = false;

                    for (var i = 0; i < targetGroupIds.Length; i++)
                    {
                        if (int.TryParse(targetGroupIds[i], out var groupId))
                        {
                            var targetGroup = Groups.FirstOrDefault(t => t.Id == groupId)
                                ?? throw new TurnierplanDomainException($"One of the target groups with id '{groupId}' does not exist.");

                            targetGroups[i] = targetGroup.CoreGroup;
                        }
                        else
                        {
                            isInvalid = true;
                            break;
                        }
                    }

                    if (isInvalid)
                    {
                        break;
                    }

                    return new GroupResultsNthRankedTeamSelector(targetGroups, ordinalNumber, placementRank);
                }

                break;
            case 'R':
                match = GroupResultsSelectorPattern().Match(input);

                if (match.Success
                    && int.TryParse(match.Groups["TargetGroupId"].Value, out targetGroupId)
                    && int.TryParse(match.Groups["TargetGroupPosition"].Value, out var targetGroupPosition))
                {
                    var targetGroup = Groups.FirstOrDefault(t => t.Id == targetGroupId)
                        ?? throw new TurnierplanDomainException($"The target group with id '{targetGroupId}' does not exist.");

                    return new GroupResultsTeamSelector(targetGroup.CoreGroup, targetGroupPosition);
                }

                break;
            case 'W':
            case 'L':
                match = MatchSelectorPattern().Match(input);

                if (match.Success && int.TryParse(match.Groups["TargetMatchId"].Value, out var targetMatchId))
                {
                    var mode = match.Groups["Mode"].Value == "W" ? MatchTeamSelector.Mode.Winner : MatchTeamSelector.Mode.Loser;
                    var targetMatch = Matches.FirstOrDefault(t => t.Id == targetMatchId)
                        ?? throw new TurnierplanDomainException($"The target match with id '{targetMatchId}' does not exist.");

                    return new MatchTeamSelector(targetMatch.CoreMatch, mode);
                }

                break;
            case 'T':
                match = StaticTeamSelectorPattern().Match(input);

                if (match.Success && int.TryParse(match.Groups["TargetTeamId"].Value, out var targetTeamId))
                {
                    var targetTeam = Teams.FirstOrDefault(t => t.Id == targetTeamId)
                        ?? throw new TurnierplanDomainException($"The target team with id '{targetTeamId}' does not exist.");

                    return new StaticTeamSelector(targetTeam.CoreTeam);
                }

                break;
        }

        throw new TurnierplanDomainException($"Malformed team selector: '{input}'");
    }

    [GeneratedRegex(@"^G(?<TargetGroupId>\d+)/(?<TargetTeamIndex>\d+)$")]
    private static partial Regex GroupDefinitionSelectorPattern();

    [GeneratedRegex(@"^N(?<TargetGroupIds>\d+(?:,\d+)*)/(?<OrdinalNumber>\d+)/(?<PlacementRank>\d+)$")]
    private static partial Regex GroupResultsNthRankedSelectorPattern();

    [GeneratedRegex(@"^R(?<TargetGroupId>\d+)/(?<TargetGroupPosition>\d+)$")]
    private static partial Regex GroupResultsSelectorPattern();

    [GeneratedRegex(@"^(?<Mode>[WL])(?<TargetMatchId>\d+)$")]
    private static partial Regex MatchSelectorPattern();

    [GeneratedRegex(@"^T(?<TargetTeamId>\d+)$")]
    private static partial Regex StaticTeamSelectorPattern();
}
