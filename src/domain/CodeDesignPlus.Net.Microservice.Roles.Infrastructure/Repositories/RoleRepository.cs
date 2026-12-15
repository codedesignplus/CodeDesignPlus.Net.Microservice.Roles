namespace CodeDesignPlus.Net.Microservice.Roles.Infrastructure.Repositories;

public class RoleRepository(IServiceProvider serviceProvider, IOptions<MongoOptions> mongoOptions, ILogger<RoleRepository> logger) 
    : RepositoryBase(serviceProvider, mongoOptions, logger), IRoleRepository
{
    /// <inheritdoc />
    public async Task<bool> CreateIfAbsentAsync(RoleAggregate role, CancellationToken cancellationToken)
    {
        try
        {
            await CreateAsync(role, cancellationToken);

            return true;
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }

    /// <inheritdoc/>
    public Task<List<RoleAggregate>> GetSnapshotPageAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        // Van también los borrados, marcados: la copia los quita de sus listas aunque no estuviera escuchando al borrarse.
        return GetCollection<RoleAggregate>()
            .Find(Builders<RoleAggregate>.Filter.Empty)
            .SortBy(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);
    }
}
