using Turnierplan.Server.Domain;

namespace Turnierplan.Server.Application.Venues.CreateVenue;

internal sealed record CreateVenueResponse
{
    public required PublicId Id { get; init; }

    public required string ScopeId { get; init; }

    public required string Name { get; init; }
}
