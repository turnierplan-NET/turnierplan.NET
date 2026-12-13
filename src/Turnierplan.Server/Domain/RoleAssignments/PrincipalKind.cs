namespace Turnierplan.Server.Domain.RoleAssignments;

internal enum PrincipalKind
{
    // Note: Don't change enum values (DB serialization)

    ApiKey = 1,
    User = 2
}
