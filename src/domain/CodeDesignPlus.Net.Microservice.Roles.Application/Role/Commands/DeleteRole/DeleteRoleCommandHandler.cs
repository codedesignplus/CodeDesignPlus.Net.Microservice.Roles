namespace CodeDesignPlus.Net.Microservice.Roles.Application.Role.Commands.DeleteRole;

public class DeleteRoleCommandHandler(IRoleRepository repository, IUserContext user, IPubSub pubsub) : ICommandHandler<DeleteRoleCommand>
{
    public async ValueTask<Unit> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        ApplicationGuard.IsNull(request, Errors.InvalidRequest);

        var aggregate = await repository.FindAsync<RoleAggregate>(request.Id, cancellationToken);

        ApplicationGuard.IsNull(aggregate, Errors.RoleNotFound);

        aggregate.Delete(user.IdUser);

        await repository.DeleteAsync<RoleAggregate>(aggregate.Id, cancellationToken);

        await pubsub.PublishAsync(aggregate.GetAndClearEvents(), cancellationToken);

        return Unit.Value;
    }
}