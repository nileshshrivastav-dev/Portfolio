using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Portfolio.Helpers;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

/// <summary>
/// Shared CRUD and reordering behaviour for the ordered content sections. Derived
/// services override <see cref="Repository"/>, the search predicate and the delete
/// hook; everything else is identical across sections and lives here once.
/// </summary>
public abstract class ContentServiceBase<TEntity> : IContentService<TEntity>
    where TEntity : BaseEntity, IOrderedEntity
{
    protected readonly IUnitOfWork UnitOfWork;
    protected readonly ILogger Logger;

    protected ContentServiceBase(IUnitOfWork unitOfWork, ILogger logger)
    {
        UnitOfWork = unitOfWork;
        Logger = logger;
    }

    protected abstract IRepository<TEntity> Repository { get; }

    /// <summary>Ordered list used by the public site and the admin index.</summary>
    public abstract Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Free-text filter for the admin index. Null means the section has no search box.
    /// </summary>
    protected virtual Expression<Func<TEntity, bool>>? BuildSearchPredicate(string searchTerm) => null;

    /// <summary>Runs inside DeleteAsync, after the row is committed, e.g. to remove an uploaded image.</summary>
    protected virtual Task OnDeletedAsync(TEntity entity, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    public virtual Task<PagedResult<TEntity>> GetPagedAsync(
        int pageNumber, int pageSize, string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var predicate = string.IsNullOrWhiteSpace(searchTerm)
            ? null
            : BuildSearchPredicate(searchTerm.Trim());

        return Repository.GetPagedAsync(
            pageNumber,
            pageSize,
            predicate,
            query => query.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id),
            cancellationToken);
    }

    public virtual Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Repository.GetByIdAsync(id, cancellationToken);

    public virtual async Task<int> CreateAsync(
        TEntity entity, CancellationToken cancellationToken = default)
    {
        // A new record with no explicit position goes to the end of the list.
        if (entity.DisplayOrder <= 0)
        {
            entity.DisplayOrder = await NextDisplayOrderAsync(cancellationToken);
        }

        await Repository.AddAsync(entity, cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        Logger.LogInformation(
            "Created {EntityType} {EntityId}.", typeof(TEntity).Name, entity.Id);

        return entity.Id;
    }

    public virtual async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Repository.Update(entity);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        Logger.LogInformation(
            "Updated {EntityType} {EntityId}.", typeof(TEntity).Name, entity.Id);
    }

    public virtual async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        Repository.Remove(entity);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        await OnDeletedAsync(entity, cancellationToken);

        Logger.LogInformation("Deleted {EntityType} {EntityId}.", typeof(TEntity).Name, id);
        return true;
    }

    public virtual async Task<bool> MoveAsync(
        int id, bool moveUp, CancellationToken cancellationToken = default)
    {
        // Load the whole section tracked, in one query. These lists are tens of rows
        // at most, and rewriting the full sequence guarantees the result has no
        // duplicate or gapped order values however the data got there.
        var ordered = await Repository.QueryTracked()
            .OrderBy(e => e.DisplayOrder)
            .ThenByDescending(e => e.Id)
            .ToListAsync(cancellationToken);

        var index = ordered.FindIndex(e => e.Id == id);
        if (index < 0)
        {
            return false;
        }

        var targetIndex = moveUp ? index - 1 : index + 1;
        if (targetIndex < 0 || targetIndex >= ordered.Count)
        {
            return false;
        }

        (ordered[index], ordered[targetIndex]) = (ordered[targetIndex], ordered[index]);

        for (var i = 0; i < ordered.Count; i++)
        {
            ordered[i].DisplayOrder = i + 1;
        }

        await UnitOfWork.SaveChangesAsync(cancellationToken);

        Logger.LogInformation(
            "Moved {EntityType} {EntityId} {Direction}.",
            typeof(TEntity).Name, id, moveUp ? "up" : "down");

        return true;
    }

    public virtual Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        Repository.CountAsync(cancellationToken: cancellationToken);

    private async Task<int> NextDisplayOrderAsync(CancellationToken cancellationToken)
    {
        var all = await Repository.GetAllAsync(cancellationToken);
        return all.Count == 0 ? 1 : all.Max(e => e.DisplayOrder) + 1;
    }
}
