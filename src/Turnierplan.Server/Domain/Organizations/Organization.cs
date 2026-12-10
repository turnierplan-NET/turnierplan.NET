using Turnierplan.Server.Domain.Projects;
using Turnierplan.Server.Domain.Venues;

namespace Turnierplan.Server.Domain.Organizations;

internal sealed class Organization : EntityBase<long>, IEntityWithPublicId
{
    private readonly List<Project> _projects = [];
    private readonly List<Venue> _venues = [];

    public Organization(string name)
    {
        Id = 0;
        PublicId = new PublicId();
        CreatedAt = DateTime.UtcNow;
        Name = name;
    }

    public Organization(long id, PublicId publicId, DateTime createdAt, string name)
    {
        Id = id;
        PublicId = publicId;
        CreatedAt = createdAt;
        Name = name;
    }

    public override long Id { get; protected set; }

    public PublicId PublicId { get; }

    public DateTime CreatedAt { get; }

    public string Name { get; set; }

    public IReadOnlyList<Project> Projects => _projects.AsReadOnly();

    public IReadOnlyList<Venue> Venues => _venues.AsReadOnly();

    public Project AddProject(string name)
    {
        var project = new Project(this, name);
        _projects.Add(project);

        return project;
    }

    public Venue AddVenue(string name, string description)
    {
        var venue = new Venue(this, name, description);
        _venues.Add(venue);

        return venue;
    }
}
