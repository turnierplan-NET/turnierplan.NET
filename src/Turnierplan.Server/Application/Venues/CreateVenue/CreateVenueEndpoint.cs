using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turnierplan.Server.Domain.Organizations;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
using Turnierplan.Server.Infrastructure.Endpoints;

namespace Turnierplan.Server.Application.Venues.CreateVenue;

internal sealed class CreateVenueEndpoint : EndpointBase<CreateVenueResponse>
{
    public CreateVenueEndpoint()
        : base(HttpMethod.Post, "/venues", PolicyNames.Default)
    {
    }

    public static async Task<IResult> HandleAsync(
        [FromBody, Permission(typeof(Organization), Permission.GenericWrite, nameof(CreateVenueRequest.OrganizationId))] CreateVenueRequest request,
        TurnierplanContext context,
        ResponseRolesStore responseRolesStore,
        CancellationToken cancellationToken)
    {
        var organization = await context.Organizations.Where(x => x.PublicId == request.OrganizationId).FirstAsync(cancellationToken);

        var venue = organization.AddVenue(request.Name, string.Empty);

        await context.SaveChangesAsync(cancellationToken);

        await responseRolesStore.AddRolesToResponseHeaderAsync(venue, cancellationToken);

        return Results.Ok(new CreateVenueResponse
        {
            Id = venue.PublicId,
            ScopeId = ScopeIdentifier.Create(venue),
            Name = venue.Name
        });
    }
}
