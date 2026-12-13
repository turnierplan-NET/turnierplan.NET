using Turnierplan.Core;

namespace Turnierplan.Server.Domain.Tournaments;

internal sealed class Match : EntityBase<long>
{
    public Match(int index, short court, DateTime? kickoff, string teamSelectorA, string teamSelectorB, Group? group)
    {
        Id = 0;
        Index = index;
        Court = court;
        Kickoff = kickoff;
        TeamSelectorA = teamSelectorA;
        TeamSelectorB = teamSelectorB;
        Group = group;
    }

    public Match(int index, short court, DateTime? kickoff, string teamSelectorA, string teamSelectorB, int? finalsRound, int? playoffPosition)
    {
        Id = 0;
        Index = index;
        Court = court;
        Kickoff = kickoff;
        TeamSelectorA = teamSelectorA;
        TeamSelectorB = teamSelectorB;
        FinalsRound = finalsRound;
        PlayoffPosition = playoffPosition;
    }

    public Match(long id, int index, short court, DateTime? kickoff, string teamSelectorA, string teamSelectorB, int? finalsRound, int? playoffPosition, bool? isCurrentlyPlaying, int? scoreA, int? scoreB, MatchOutcomeType? outcomeType)
    {
        Id = id;
        Index = index;
        Court = court;
        Kickoff = kickoff;
        TeamSelectorA = teamSelectorA;
        TeamSelectorB = teamSelectorB;
        FinalsRound = finalsRound;
        PlayoffPosition = playoffPosition;
        IsCurrentlyPlaying = isCurrentlyPlaying;
        ScoreA = scoreA;
        ScoreB = scoreB;
        OutcomeType = outcomeType;
    }

    public override long Id { get; protected set; }

    public int Index { get; set; }

    public short Court { get; set; }

    public DateTime? Kickoff { get; set; }

    public string TeamSelectorA { get; set; }

    public string TeamSelectorB { get; set; }

    public int? FinalsRound { get; }

    public int? PlayoffPosition { get; }

    public bool? IsCurrentlyPlaying { get; set; }

    public int? ScoreA { get; set; }

    public int? ScoreB { get; set; }

    public MatchOutcomeType? OutcomeType { get; set; }

    public Group? Group { get; set; }

    public Core.Match CoreMatch
    {
        get => field ?? throw new TurnierplanDomainException($"Call '{nameof(Tournament)}.{nameof(Tournament.InitializeCore)}()' first before accessing '{nameof(CoreMatch)}'.");
        set
        {
            if (field is not null)
            {
                throw new TurnierplanDomainException($"The '{nameof(CoreMatch)}' can only be set once.");
            }

            field = value;
        }
    }
}
