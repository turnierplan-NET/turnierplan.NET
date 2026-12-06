using Turnierplan.Server.Domain;

namespace Turnierplan.Server.Application.Venues.GetVenue;

internal sealed record GetVenueResponse
{
    public required PublicId Id { get; init; }

    public required PublicId OrganizationId { get; init; }

    public required string Scope { get; init; }

    public required string Name { get; init; }

    public required string Description { get; init; }

    public required string[] AddressDetails { get; init; }

    public required string[] ExternalLinks { get; init; }
}
