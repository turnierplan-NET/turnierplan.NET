namespace Turnierplan.Server.Domain.Tournaments;

internal sealed class RankingOverwrite : EntityBase<long>
{
    public RankingOverwrite(int placementRank, bool hideRanking, Team? assignTeam)
    {
        Id = 0;
        PlacementRank = placementRank;
        HideRanking = hideRanking;
        AssignTeam = assignTeam;
    }

    public RankingOverwrite(long id, int placementRank, bool hideRanking)
    {
        Id = id;
        PlacementRank = placementRank;
        HideRanking = hideRanking;
    }

    public override long Id { get; protected set; }

    public int PlacementRank { get; }

    public bool HideRanking { get; }

    public Team? AssignTeam { get; }

    public Core.RankingOverwrite CoreRankingOverwrite
    {
        get => field ?? throw new TurnierplanDomainException($"Call '{nameof(Tournament)}.{nameof(Tournament.InitializeCore)}()' first before accessing '{nameof(CoreRankingOverwrite)}'.");
        set
        {
            if (field is not null)
            {
                throw new TurnierplanDomainException($"The '{nameof(CoreRankingOverwrite)}' can only be set once.");
            }

            field = value;
        }
    }
}
