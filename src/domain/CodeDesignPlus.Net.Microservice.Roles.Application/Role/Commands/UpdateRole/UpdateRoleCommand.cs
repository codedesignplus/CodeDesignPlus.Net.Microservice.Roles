namespace CodeDesignPlus.Net.Microservice.Roles.Application.Role.Commands.UpdateRole;

/// <summary>
/// Replaces the data of a role.
/// </summary>
/// <param name="Id">The identifier of the role. Taken from the route; the value in the body is ignored. <example>20000000-0000-0000-0000-000000000001</example></param>
/// <param name="Name">The name of the role, as people see it when it is assigned (up to 100 characters). <example>Administrador</example></param>
/// <param name="Description">What the role is for and who should have it (up to 500 characters). <example>Runs the day-to-day operation of the organization and manages its users.</example></param>
/// <param name="IsActive">Whether the role can be assigned to people. <example>true</example></param>
[DtoGenerator]
public record UpdateRoleCommand(Guid Id, string Name, string Description, bool IsActive) : ICommand;

public class Validator : AbstractValidator<UpdateRoleCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
        RuleFor(x => x.Name).NotEmpty().NotNull().MaximumLength(FieldLength.Name);
        RuleFor(x => x.Description).NotEmpty().NotNull().MaximumLength(FieldLength.Description);

    }
}
