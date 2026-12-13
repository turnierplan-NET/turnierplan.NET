namespace Turnierplan.Server.Domain.Tournaments;

internal sealed class Group : EntityBase<long>
{
    public Group(char alphabeticalId, string? displayName = null)
    {
        Id = 0;
        AlphabeticalId = alphabeticalId;
        DisplayName = displayName;
    }

    public Group(long id, char alphabeticalId, string? displayName)
    {
        Id = id;
        AlphabeticalId = alphabeticalId;
        DisplayName = displayName;
    }

    public override long Id { get; protected set; }

    public char AlphabeticalId { get; set; }

    public string? DisplayName { get; set; }

    public List<GroupParticipant> Participants { get; set; } = [];

    public Core.Group CoreGroup
    {
        get => field ?? throw new TurnierplanDomainException($"Call '{nameof(Tournament)}.{nameof(Tournament.InitializeCore)}()' first before accessing '{nameof(CoreGroup)}'.");
        set
        {
            if (field is not null)
            {
                throw new TurnierplanDomainException($"The '{nameof(CoreGroup)}' can only be set once.");
            }

            field = value;
        }
    }
}
