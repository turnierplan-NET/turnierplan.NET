using Microsoft.AspNetCore.Mvc;
using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Venues;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
using Turnierplan.Server.Infrastructure.Database.Extensions;
using Turnierplan.Server.Infrastructure.Endpoints;

namespace Turnierplan.Server.Application.Venues.DeleteVenue;

internal sealed class DeleteVenueEndpoint : EndpointBase
{
    public DeleteVenueEndpoint()
        : base(HttpMethod.Delete, "/venues/{id}", PolicyNames.Default)
    {
    }

    public static async Task<IResult> HandleAsync(
        [FromRoute, Permission(typeof(Venue), Permission.GenericRead)] PublicId id,
        TurnierplanContext context,
        CancellationToken cancellationToken)
    {
        var venue = await context.Venues.FindByPublicIdAsync(id, cancellationToken);

        if (venue is null)
        {
            return Results.NotFound();
        }

        context.Venues.Remove(venue);

        await context.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }
}
