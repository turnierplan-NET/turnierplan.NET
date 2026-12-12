namespace Turnierplan.Server.Domain.Tournaments;

internal sealed class GroupParticipant
{
    public GroupParticipant(Group group, Team team, int order, int priority)
    {
        Group = group;
        Team = team;
        Order = order;
        Priority = priority;
    }

    public GroupParticipant(int order, int priority)
    {
        Order = order;
        Priority = priority;
    }

    public Group Group { get; private set; } = null!;

    public Team Team { get; private set; } = null!;

    public int Order { get; set; }

    public int Priority { get; set; }
}