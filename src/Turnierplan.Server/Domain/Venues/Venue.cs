using Turnierplan.Server.Domain.Organizations;

namespace Turnierplan.Server.Domain.Venues;

internal sealed class Venue : EntityBase<long>, IEntityWithPublicId
{
    public Venue(Organization organization, string name, string description)
    {
        Id = 0;
        Organization = organization;
        PublicId = new PublicId();
        CreatedAt = DateTime.UtcNow;
        Name = name;
        Description = description;
    }

    public Venue(long id, PublicId publicId, DateTime createdAt, string name, string description)
    {
        Id = id;
        PublicId = publicId;
        CreatedAt = createdAt;
        Name = name;
        Description = description;
    }

    public override long Id { get; protected set; }

    [InheritPermissions]
    public Organization Organization { get; private set; } = null!;

    public PublicId PublicId { get; }

    public DateTime CreatedAt { get; }

    public string Name { get; set; }

    public string Description { get; set; }

    public List<string> AddressDetails { get; set; } = [];

    public List<string> ExternalLinks { get; set; } = [];
}
