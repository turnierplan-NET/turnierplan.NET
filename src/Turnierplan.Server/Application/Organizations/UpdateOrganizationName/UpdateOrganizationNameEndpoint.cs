using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Organizations;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
using Turnierplan.Server.Infrastructure.Endpoints;

namespace Turnierplan.Server.Application.Organizations.UpdateOrganizationName;

internal sealed class UpdateOrganizationNameEndpoint : EndpointBase
{
    public UpdateOrganizationNameEndpoint()
        : base(HttpMethod.Patch, "/organizations/{id}/name", PolicyNames.Default)
    {
    }

    public static async Task<IResult> HandleAsync(
        [FromRoute, Permission(typeof(Organization), Permission.PrivilegedWrite)] PublicId id,
        [FromBody] UpdateOrganizationNameRequest request,
        TurnierplanContext context,
        CancellationToken cancellationToken)
    {
        var organization = await context.Organizations.Where(x => x.PublicId == id).FirstAsync(cancellationToken);

        organization.Name = request.Name;

        await context.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }
}
