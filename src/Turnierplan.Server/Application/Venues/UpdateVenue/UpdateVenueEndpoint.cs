using Microsoft.AspNetCore.Mvc;
using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Venues;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
using Turnierplan.Server.Infrastructure.Database.Extensions;
using Turnierplan.Server.Infrastructure.Endpoints;

namespace Turnierplan.Server.Application.Venues.UpdateVenue;

internal sealed class UpdateVenueEndpoint : EndpointBase
{
    public UpdateVenueEndpoint()
        : base(HttpMethod.Put, "/venues/{id}", PolicyNames.Default)
    {
    }

    public static async Task<IResult> HandleAsync(
        [FromRoute, Permission(typeof(Venue), Permission.GenericWrite)] PublicId id,
        [FromBody] UpdateVenueRequest request,
        TurnierplanContext context,
        CancellationToken cancellationToken)
    {
        var venue = await context.Venues.FindByPublicIdAsync(id, cancellationToken);

        if (venue is null)
        {
            return Results.NotFound();
        }

        venue.Name = request.Name;
        venue.Description = request.Description;
        venue.AddressDetails = [..request.AddressDetails];
        venue.ExternalLinks = [..request.ExternalLinks];

        await context.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }
}
