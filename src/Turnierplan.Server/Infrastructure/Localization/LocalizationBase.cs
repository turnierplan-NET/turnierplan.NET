using Turnierplan.Core;
using Turnierplan.Core.Configuration;
using Turnierplan.Core.TeamSelectors;

namespace Turnierplan.Server.Infrastructure.Localization;

internal abstract class LocalizationBase : ILocalization
{
    public abstract string Get(string key);

    public abstract string Get(string key, object arg0);

    public abstract string Get(string key, object arg0, object arg1);

    public abstract string Get(string key, object arg0, object arg1, object arg2);

    public abstract string Get(string key, params object[] args);

    public string LocalizeGroupName(Group group)
    {
        return group.DisplayName ?? Get("Documents.Common.DefaultGroupName", group.AlphabeticalId);
    }

    public string LocalizeMatchDisplayName(Match match)
    {
        if (match.IsGroupMatch)
        {
            return Get("Documents.Common.MatchTypes.GroupMatch");
        }

        if (match.PlayoffPosition == 1)
        {
            return Get("Documents.Common.MatchTypes.Final");
        }

        if (match.PlayoffPosition is not null)
        {
            return Get("Documents.Common.MatchTypes.RankingMatch", match.PlayoffPosition);
        }

        return match.FinalsRound switch
        {
            (int)FinalsRoundOrder.SemiFinals => Get("Documents.Common.MatchTypes.SemiFinal"),
            (int)FinalsRoundOrder.QuarterFinals => Get("Documents.Common.MatchTypes.QuarterFinal"),
            (int)FinalsRoundOrder.EighthFinals => Get("Documents.Common.MatchTypes.EighthFinal"),
            not null => Get("Documents.Common.MatchTypes.XFinal", Math.Pow(2, match.FinalsRound.Value)),
            _ => string.Empty
        };
    }

    public string LocalizeTeamSelector(TeamSelectorBase teamSelector, Tournament tournament)
    {
        string groupName;

        switch (teamSelector)
        {
            case GroupDefinitionTeamSelector groupDefinitionSelector:
                groupName = LocalizeGroupName(groupDefinitionSelector.TargetGroup);
                return Get("Documents.Common.TeamSelectors.GroupDefinition", groupDefinitionSelector.TargetTeamIndex + 1, groupName);
            case GroupResultsNthRankedTeamSelector groupResultsNthRankedSelector:
                // TODO: Display source groups if != all groups
                var ordinal = groupResultsNthRankedSelector.OrdinalNumber + 1;
                var ranking = groupResultsNthRankedSelector.PlacementRank;
                var ordinalText = ordinal <= 4
                    ? Get($"Documents.Common.TeamSelectors.NthRanked.Ordinals.{ordinal}")
                    : Get("Documents.Common.TeamSelectors.NthRanked.Ordinals.X", ordinal);
                var rankingText = ranking <= 5
                    ? Get($"Documents.Common.TeamSelectors.NthRanked.Rankings.{ranking}")
                    : Get("Documents.Common.TeamSelectors.NthRanked.Rankings.X", ranking);
                return Get("Documents.Common.TeamSelectors.NthRanked.Combined", ordinalText, rankingText);
            case GroupResultsTeamSelector groupResultsSelector:
                groupName = LocalizeGroupName(groupResultsSelector.TargetGroup);
                return Get("Documents.Common.TeamSelectors.GroupResults", groupResultsSelector.TargetGroupPosition, groupName);
            case MatchTeamSelector { SelectionMode: MatchTeamSelector.Mode.Winner } winnerMatchSelector:
                return Get("Documents.Common.TeamSelectors.MatchWinner", winnerMatchSelector.TargetMatch.Index);
            case MatchTeamSelector { SelectionMode: MatchTeamSelector.Mode.Loser } loserMatchSelector:
                return Get("Documents.Common.TeamSelectors.MatchLoser", loserMatchSelector.TargetMatch.Index);
            case StaticTeamSelector staticTeamSelector:
                return staticTeamSelector.TargetTeam.Name;
            default:
                throw new NotSupportedException($"Team selector of type '{teamSelector.GetType().Name}' cannot be converted to translated string.");
        }
    }
}
