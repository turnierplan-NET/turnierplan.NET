namespace Turnierplan.Server.Application.Venues.GetVenues;

internal sealed class GetVenuesResponse
{
    public required GetVenuesResponseItem[] Venues { get; init; }
}
