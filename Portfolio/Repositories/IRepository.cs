using System.Linq.Expressions;
using Portfolio.Helpers;
using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

/// <summary>
/// Read/write access to a single aggregate. Write methods only stage changes —
/// <see cref="IUnitOfWork.SaveChangesAsync"/> commits them, so a service can group
/// several repository calls into one transaction.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);

    Task<PagedResult<T>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

    void Update(T entity);

    void Remove(T entity);

    void RemoveRange(IEnumerable<T> entities);

    /// <summary>
    /// Escape hatch for queries the interface does not cover. Returns a no-tracking
    /// queryable; use it for reads only.
    /// </summary>
    IQueryable<T> Query();

    /// <summary>
    /// Tracked equivalent of <see cref="Query"/>, for the rare case where a service
    /// needs to load several rows and then edit them in place.
    /// </summary>
    IQueryable<T> QueryTracked();
}
