using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Organizations;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
using Turnierplan.Server.Infrastructure.Endpoints;

namespace Turnierplan.Server.Application.Venues.GetVenues;

internal sealed class GetVenuesEndpoint : EndpointBase<GetVenuesResponse>
{
    public GetVenuesEndpoint()
        : base(HttpMethod.Get, "/venues", PolicyNames.Default)
    {
    }

    public static async Task<IResult> HandleAsync(
        [FromQuery, Permission(typeof(Organization), Permission.GenericRead)] PublicId organizationId,
        TurnierplanContext context,
        ResponseRolesStore responseRolesStore,
        CancellationToken cancellationToken)
    {
        var venues = await context.Venues
            .Where(x => x.Organization.PublicId == organizationId)
            .ToArrayAsync(cancellationToken);

        // TODO: Implement pagination (at some point later)
        // TODO: Check if we need the roles in the response because evaluation can be quite expensive

        foreach (var venue in venues)
        {
            await responseRolesStore.AddRolesToResponseHeaderAsync(venue, cancellationToken);
        }

        return Results.Ok(new GetVenuesResponse
        {
            Venues =
            [
                .. venues.Select(venue => new GetVenuesResponseItem
                {
                    Id = venue.PublicId,
                    Scope = ScopeIdentifier.Create(venue),
                    Name = venue.Name,
                    Description = venue.Description,
                    AddressDetails = [..venue.AddressDetails],
                    ExternalLinks = [..venue.ExternalLinks]
                })
            ]
        });
    }
}
