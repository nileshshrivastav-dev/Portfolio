using Portfolio.Helpers;
using Portfolio.Models.Entities;

namespace Portfolio.Services;

/// <summary>
/// The CRUD-plus-reorder contract shared by every hand-ordered content section of
/// the admin panel (experience, education, projects, skills, certifications, links).
/// </summary>
public interface IContentService<TEntity> where TEntity : BaseEntity, IOrderedEntity
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<TEntity>> GetPagedAsync(
        int pageNumber, int pageSize, string? searchTerm = null,
        CancellationToken cancellationToken = default);

    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Persists a new record and returns its identity.</summary>
    Task<int> CreateAsync(TEntity entity, CancellationToken cancellationToken = default);

    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Returns false when the id no longer exists.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Swaps the record with its neighbour in display order. Returns false at the
    /// end of the list, where there is nothing to swap with.
    /// </summary>
    Task<bool> MoveAsync(int id, bool moveUp, CancellationToken cancellationToken = default);

    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
