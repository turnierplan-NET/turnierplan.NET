namespace Turnierplan.Server.Domain.Tournaments;

internal sealed class Team : EntityBase<long>
{
    public Team(string name, bool outOfCompetition, DateTime? entryFeePaidAt = null)
    {
        Id = 0;
        Name = name;
        OutOfCompetition = outOfCompetition;
        EntryFeePaidAt = entryFeePaidAt;
    }

    public Team(long id, string name, bool outOfCompetition, DateTime? entryFeePaidAt)
    {
        Id = id;
        Name = name;
        OutOfCompetition = outOfCompetition;
        EntryFeePaidAt = entryFeePaidAt;
    }

    public override long Id { get; protected set; }

    public string Name { get; set; }

    public bool OutOfCompetition { get; set; }

    public DateTime? EntryFeePaidAt { get; set; }

    public Core.Team CoreTeam
    {
        get => field ?? throw new TurnierplanDomainException($"Call '{nameof(Tournament)}.{nameof(Tournament.InitializeCore)}()' first before accessing '{nameof(CoreTeam)}'.");
        set
        {
            if (field is not null)
            {
                throw new TurnierplanDomainException($"The '{nameof(CoreTeam)}' can only be set once.");
            }

            field = value;
        }
    }
}
