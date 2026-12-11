using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turnierplan.Server.Domain;
using Turnierplan.Server.Domain.Projects;
using Turnierplan.Server.Infrastructure.Authorization;
using Turnierplan.Server.Infrastructure.Database;
using Turnierplan.Server.Infrastructure.Endpoints;

namespace Turnierplan.Server.Application.Projects.GetProject;

internal sealed class GetProjectEndpoint : EndpointBase<GetProjectResponse>
{
    public GetProjectEndpoint()
        : base(HttpMethod.Get, "/projects/{id}", PolicyNames.Default)
    {
    }

    public static async Task<IResult> HandleAsync(
        [FromRoute, Permission(typeof(Project), Permission.GenericRead)] PublicId id,
        TurnierplanContext context,
        ResponseRolesStore responseRolesStore,
        CancellationToken cancellationToken)
    {
        var project = await context.Projects.Where(x => x.PublicId == id).Include(project => project.Organization).FirstOrDefaultAsync(cancellationToken);

        if (project is null)
        {
            return Results.NotFound();
        }

        await responseRolesStore.AddRolesToResponseHeaderAsync(project, cancellationToken);

        return Results.Ok(new GetProjectResponse
        {
            Id = project.PublicId,
            OrganizationId = project.Organization.PublicId,
            Scope = ScopeIdentifier.Create(project),
            Name = project.Name
        });
    }
}
