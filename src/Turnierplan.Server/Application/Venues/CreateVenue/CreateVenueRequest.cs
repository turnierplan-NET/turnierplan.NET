using Turnierplan.Server.Domain;

namespace Turnierplan.Server.Application.Venues.CreateVenue;

internal sealed class CreateVenueRequest
{
    public required PublicId OrganizationId { get; init; }

    public required string Name { get; init; }
}
