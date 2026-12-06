namespace CodeDesignPlus.Net.Microservice.Roles.Application.Role.DataTransferObjects;

/// <summary>
/// A role of the catalog: a named group people are assigned to, such as an administrator or an accountant. What each
/// role is allowed to do is configured in the access control service.
/// </summary>
public class RoleDto : IDtoBase
{
    /// <summary>
    /// The identifier of the role.
    /// </summary>
    /// <example>20000000-0000-0000-0000-000000000001</example>
    public required Guid Id { get; set; }

    /// <summary>
    /// The name of the role, as people see it when it is assigned.
    /// </summary>
    /// <example>Administrador</example>
    public string? Name { get; set; }

    /// <summary>
    /// What the role is for and who should have it.
    /// </summary>
    /// <example>Runs the day-to-day operation of the organization and manages its users.</example>
    public string? Description { get; set; }

    /// <summary>
    /// Whether the role can be assigned to people.
    /// </summary>
    /// <example>true</example>
    public bool IsActive { get; set; }
}