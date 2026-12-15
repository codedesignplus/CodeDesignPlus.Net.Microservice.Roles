using CodeDesignPlus.Net.Core.Abstractions.Snapshots;
using CodeDesignPlus.Net.Microservice.Roles.Domain.DomainEvents;
using CodeDesignPlus.Net.Microservice.Roles.Domain.Repositories;

namespace CodeDesignPlus.Net.Microservice.Roles.Rest.Snapshots;

/// <summary>
/// Contesta la foto de los roles que piden al arrancar las copias de otros micros, empezando por la de Organización para
/// la plantilla de puesta en marcha (pendings/748). El SDK la descubre en este ensamblado y publica cada página dirigida a
/// quien la pidió.
/// </summary>
/// <remarks>
/// El catálogo es de la plataforma: una petición de una sola copropiedad recibe igual todos los registros, porque
/// ninguno es de ella.
/// </remarks>
/// <param name="repository">El repositorio dueño.</param>
public class RoleSnapshotSource(IRoleRepository repository) : ISnapshotSource<RoleSnapshotDomainEvent>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<RoleSnapshotDomainEvent>> GetPageAsync(Guid? tenant, int page, int pageSize, CancellationToken cancellationToken)
    {
        var items = await repository.GetSnapshotPageAsync(page, pageSize, cancellationToken);

        return [.. items.Select(x => x.TakeSnapshot())];
    }
}
