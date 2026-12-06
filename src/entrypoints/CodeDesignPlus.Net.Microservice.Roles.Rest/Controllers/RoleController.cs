using System.ComponentModel;
using CodeDesignPlus.Net.Core.Abstractions.Models.Pager;
using CodeDesignPlus.Net.Microservice.Roles.Application.Role.DataTransferObjects;

namespace CodeDesignPlus.Net.Microservice.Roles.Rest.Controllers;

/// <summary>
/// Roles: the catalog of the groups people are assigned to, such as an administrator or an accountant. Each role has
/// a name and a description; what it is allowed to do is configured in the access control service.
/// </summary>
/// <remarks>
/// Every operation needs a token.
/// </remarks>
/// <param name="mediator">Mediator instance for sending commands and queries.</param>
/// <param name="mapper">Mapper instance for mapping between DTOs and commands/queries.</param>
[Route("api/[controller]")]
[ApiController]
[Description("Roles")]
public class RoleController(IMediator mediator, IMapper mapper) : ControllerBase
{
    /// <summary>
    /// Lists the roles
    /// </summary>
    /// <remarks>
    /// Filter, sort and page with the query parameters. For example, the active roles by name:
    /// <c>filters=isActive=true&amp;orderBy=name</c>. Deleted roles are not listed.
    /// </remarks>
    /// <param name="criteria">Filters, order and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A page of roles.</returns>
    [HttpGet]
    [Description("Consultar los roles")]
    [ProducesResponseType<Pagination<RoleDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoles([FromQuery] C.Criteria criteria, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllRoleQuery(criteria), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a role
    /// </summary>
    /// <param name="id">The identifier of the role.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The role.</returns>
    [HttpGet("{id}")]
    [Description("Consultar un rol por id")]
    [ProducesResponseType<RoleDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoleById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRoleByIdQuery(id), cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Creates a role
    /// </summary>
    /// <remarks>
    /// The new role is active. The client generates the identifier, so the request can be sent again safely after a
    /// network failure: a second request with the same identifier changes nothing.
    /// </remarks>
    /// <param name="data">The role.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The role was created.</returns>
    [HttpPost]
    [Description("Crear un rol")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto data, CancellationToken cancellationToken)
    {
        await mediator.Send(mapper.Map<CreateRoleCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Updates a role
    /// </summary>
    /// <remarks>
    /// Replaces the name, the description and whether the role can be assigned.
    /// </remarks>
    /// <param name="id">The identifier of the role.</param>
    /// <param name="data">The new data of the role.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The role was updated.</returns>
    [HttpPut("{id}")]
    [Description("Actualizar un rol")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleDto data, CancellationToken cancellationToken)
    {
        data.Id = id;

        await mediator.Send(mapper.Map<UpdateRoleCommand>(data), cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Deletes a role
    /// </summary>
    /// <remarks>
    /// The role leaves the catalog: it is no longer listed and cannot be changed.
    /// </remarks>
    /// <param name="id">The identifier of the role.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The role was deleted.</returns>
    [HttpDelete("{id}")]
    [Description("Eliminar un rol")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteRole(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteRoleCommand(id), cancellationToken);

        return NoContent();
    }
}
