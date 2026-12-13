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
}
