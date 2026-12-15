namespace CodeDesignPlus.Net.Microservice.Roles.Domain.Repositories;

public interface IRoleRepository : IRepositoryBase
{
    /// <summary>
    /// Guarda el registro nuevo si su id no existe todavía (pendings/589, regla 66).
    /// </summary>
    /// <param name="role">El agregado nuevo.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns><c>false</c> si otro envío del mismo formulario ya lo guardó: el segundo choca contra la clave primaria.</returns>
    Task<bool> CreateIfAbsentAsync(RoleAggregate role, CancellationToken cancellationToken);

    /// <summary>
    /// Una página de los roles, también los borrados, ordenados por identificador: la foto que pide una copia al arrancar
    /// (pendings/748).
    /// </summary>
    /// <param name="page">La página, empezando en 1.</param>
    /// <param name="pageSize">Cuántos por página.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Los registros de la página.</returns>
    Task<List<RoleAggregate>> GetSnapshotPageAsync(int page, int pageSize, CancellationToken cancellationToken);
}
