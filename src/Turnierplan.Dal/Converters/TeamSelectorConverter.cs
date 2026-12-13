using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Turnierplan.Core.Exceptions;
using Turnierplan.Core.Tournament.TeamSelectors;

namespace Turnierplan.Dal.Converters;

public sealed partial class TeamSelectorConverter : ValueConverter<TeamSelectorBase, string>
{
    internal TeamSelectorConverter()
        : base(ts => ConvertTeamSelectorToString(ts), str => ConvertStringToTeamSelector(str))
    {
    }

    public static string ConvertTeamSelectorToString(TeamSelectorBase input)
    {
        switch (input)
        {
            case GroupDefinitionSelector groupDefinitionSelector:
                return $"G{groupDefinitionSelector.TargetGroupId}/{groupDefinitionSelector.TargetTeamIndex}";
            case GroupResultsNthRankedSelector groupResultsNthRankedSelector:
                var groupIds = string.Join(",", groupResultsNthRankedSelector.TargetGroupIds);
                return $"N{groupIds}/{groupResultsNthRankedSelector.OrdinalNumber}/{groupResultsNthRankedSelector.PlacementRank}";
            case GroupResultsSelector groupResultsSelector:
                return $"R{groupResultsSelector.TargetGroupId}/{groupResultsSelector.TargetGroupPosition}";
            case MatchSelector matchSelector:
                return $"{(matchSelector.SelectionMode is MatchSelector.Mode.Winner ? "W" : "L")}{matchSelector.TargetMatchIndex}";
            case StaticTeamSelector staticTeamSelector:
                return $"T{staticTeamSelector.TargetTeamId}";
            default:
                return string.Empty;
        }
    }
}
