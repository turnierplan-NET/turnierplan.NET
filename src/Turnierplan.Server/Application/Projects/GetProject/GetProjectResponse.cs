using Turnierplan.Server.Domain;

namespace Turnierplan.Server.Application.Projects.GetProject;

internal sealed record GetProjectResponse
{
    public required PublicId Id { get; init; }

    public required PublicId OrganizationId { get; init; }

    public required string Scope { get; init; }

    public required string Name { get; init; }
}
