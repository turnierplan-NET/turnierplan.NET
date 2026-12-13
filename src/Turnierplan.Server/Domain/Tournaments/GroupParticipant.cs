namespace Turnierplan.Server.Domain.Tournaments;

internal sealed class GroupParticipant : EntityBase<long>
{
    public GroupParticipant(Group group, Team team, int orderIndex, int priority)
    {
        Id = 0;
        Group = group;
        Team = team;
        OrderIndex = orderIndex;
        Priority = priority;
    }

    public GroupParticipant(long id, int orderIndex, int priority)
    {
        Id = id;
        OrderIndex = orderIndex;
        Priority = priority;
    }

    public override long Id { get; protected set; }

    public Group Group { get; private set; } = null!;

    public Team Team { get; private set; } = null!;

    public int OrderIndex { get; set; }

    public int Priority { get; set; }

    public Core.GroupParticipant CoreGroupParticipant
    {
        get => field ?? throw new TurnierplanDomainException($"Call '{nameof(Tournament)}.{nameof(Tournament.InitializeCore)}()' first before accessing '{nameof(CoreGroupParticipant)}'.");
        set
        {
            if (field is not null)
            {
                throw new TurnierplanDomainException($"The '{nameof(CoreGroupParticipant)}' can only be set once.");
            }

            field = value;
        }
    }
}
