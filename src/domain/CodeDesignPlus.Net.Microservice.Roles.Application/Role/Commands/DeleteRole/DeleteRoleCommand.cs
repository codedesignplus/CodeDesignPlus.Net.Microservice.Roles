namespace CodeDesignPlus.Net.Microservice.Roles.Application.Role.Commands.DeleteRole;

/// <summary>
/// Deletes a role from the catalog.
/// </summary>
/// <param name="Id">The identifier of the role. <example>20000000-0000-0000-0000-000000000001</example></param>
[DtoGenerator]
public record DeleteRoleCommand(Guid Id) : ICommand;

public class Validator : AbstractValidator<DeleteRoleCommand>
{
    public Validator()
    {
        RuleFor(x => x.Id).NotEmpty().NotNull();
    }
}
