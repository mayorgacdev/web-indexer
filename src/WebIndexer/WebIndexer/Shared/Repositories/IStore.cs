using System.Linq.Expressions;
using WebIndexer.Shared.Domain;

namespace WebIndexer.Shared.Repositories;

public interface IStore<TEntity> where TEntity : AuditableEntity
{
    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<List<TEntity>> ListAsync(CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
