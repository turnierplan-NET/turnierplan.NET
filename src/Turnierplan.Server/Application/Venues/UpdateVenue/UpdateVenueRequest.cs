namespace Turnierplan.Server.Application.Venues.UpdateVenue;

internal sealed class UpdateVenueRequest
{
    public required string Name { get; init; }

    public required string Description { get; init; }

    public required string[] AddressDetails { get; init; }

    public required string[] ExternalLinks { get; init; }
}
