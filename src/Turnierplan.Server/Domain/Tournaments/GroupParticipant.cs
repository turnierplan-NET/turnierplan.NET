namespace Turnierplan.Server.Domain.Tournaments;

internal sealed class GroupParticipant : EntityBase<long>
{
    public GroupParticipant(Group group, Team team, int order, int priority)
    {
        Id = 0;
        Group = group;
        Team = team;
        Order = order;
        Priority = priority;
    }

    public GroupParticipant(long id, int order, int priority)
    {
        Id = id;
        Order = order;
        Priority = priority;
    }

    public override long Id { get; protected set; }

    public Group Group { get; private set; } = null!;

    public Team Team { get; private set; } = null!;

    public int Order { get; set; }

    public int Priority { get; set; }
}
