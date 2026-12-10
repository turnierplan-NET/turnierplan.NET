using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Venues;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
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
        var venue = await context.Venues.Where(x => x.PublicId == id).FirstAsync(cancellationToken);

        context.Venues.Remove(venue);

        await context.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }
}
