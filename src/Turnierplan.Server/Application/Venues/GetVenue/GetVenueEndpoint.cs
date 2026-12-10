using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Venues;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
using Turnierplan.Server.Infrastructure.Endpoints;

namespace Turnierplan.Server.Application.Venues.GetVenue;

internal sealed class GetVenueEndpoint : EndpointBase<GetVenueResponse>
{
    public GetVenueEndpoint()
        : base(HttpMethod.Get, "/venues/{id}", PolicyNames.Default)
    {
    }

    public static async Task<IResult> HandleAsync(
        [FromRoute, Permission(typeof(Venue), Permission.GenericRead)] PublicId id,
        TurnierplanContext context,
        ResponseRolesStore responseRolesStore,
        CancellationToken cancellationToken)
    {
        var venue = await context.Venues.Where(x => x.PublicId == id).Include(venue => venue.Organization).FirstOrDefaultAsync(cancellationToken);

        if (venue is null)
        {
            return Results.NotFound();
        }

        await responseRolesStore.AddRolesToResponseHeaderAsync(venue, cancellationToken);

        return Results.Ok(new GetVenueResponse
        {
            Id = venue.PublicId,
            OrganizationId = venue.Organization.PublicId,
            Scope = ScopeIdentifier.Create(venue),
            Name = venue.Name,
            Description = venue.Description,
            AddressDetails = [..venue.AddressDetails],
            ExternalLinks = [..venue.ExternalLinks]
        });
    }
}
