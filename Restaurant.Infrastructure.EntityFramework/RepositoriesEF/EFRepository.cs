using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities.Base;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Infrastructure.EntityFramework.Data;

namespace Restaurant.Infrastructure.EntityFramework.RepositoriesEF;

public class EFRepository<TEntity, TId>(ApplicationDbContext context) : IRepository<TEntity, TId>
    where TEntity : Entity<TId>
    where TId : struct, IEquatable<TId>
{
    protected readonly ApplicationDbContext Context = context;

    public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(
        CancellationToken cancellationToken,
        bool asNoTracking = false)
        => await (asNoTracking
                ? Context.Set<TEntity>().AsNoTracking()
                : Context.Set<TEntity>())
            .ToListAsync(cancellationToken);

    public virtual async Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken)
        => await Context.Set<TEntity>().FindAsync([id], cancellationToken);

    public async Task<TEntity?> AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await Context.Set<TEntity>().AddAsync(entity, cancellationToken);
        return await Context.SaveChangesAsync(cancellationToken) > 0 ? entity : null;
    }

    public async Task<bool> UpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Context.Set<TEntity>().Update(entity);
        return await Context.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);

        Context.Set<TEntity>().Remove(entity);
        return await Context.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteAsync(TId id, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        return entity is not null && await DeleteAsync(entity, cancellationToken);
    }
}
