namespace Turnierplan.Server.Domain.RoleAssignments;

// TODO: Add attributes to define for which entities the corresponding roles are valid -> Then, we can filter in the frontend when assigning roles

internal enum Role
{
    // Note: Don't change enum values (DB serialization)

    #region General Roles

    /// <summary>
    /// This role grants all permissions on the target scope including the rights
    /// to delete the entity and modify role assignments.
    /// </summary>
    Owner = 1000,

    /// <summary>
    /// This role grants all permissions on the target scope excluding the rights
    /// to delete the entity and modify role assignments.
    /// </summary>
    Contributor = 1001,

    /// <summary>
    /// This role grants the permission to view the target entity but not to make modifications.
    /// </summary>
    Reader = 1002,

    #endregion

    #region Tournament Roles

    /// <summary>
    /// This role grants the permission to perform all actions in a tournament which
    /// are necessary while the tournament is played.
    /// </summary>
    Reporter = 2000,

    #endregion

    #region Tournament Planner Roles

    /// <summary>
    /// This role grants the permission to view and modify applications in a tournament planner. These actions
    /// are not allowed by the standard <see cref="Contributor"/> role because applications may contain PII.
    /// </summary>
    ApplicationOfficer = 3000,

    /// <summary>
    /// This role grants the permission to view applications in a tournament planner. These actions
    /// are not allowed by the standard <see cref="Reader"/> role because applications may contain PII.
    /// </summary>
    ApplicationReader = 3001

    #endregion
}
