using Portfolio.Helpers;
using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public interface IProjectRepository : IRepository<Project>
{
    Task<Project?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>
    /// True when another project already owns the slug. <paramref name="excludeId"/>
    /// lets an edit keep its own slug.
    /// </summary>
    Task<bool> SlugExistsAsync(
        string slug, int? excludeId = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Project>> GetFeaturedAsync(
        int count, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Project>> GetPublishedAsync(CancellationToken cancellationToken = default);

    /// <summary>Published projects filtered by free text and technology, newest-ordered.</summary>
    Task<PagedResult<Project>> SearchPublishedAsync(
        string? searchTerm,
        string? technology,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>Distinct technology names across published projects, for the filter chips.</summary>
    Task<IReadOnlyList<string>> GetTechnologiesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Increments the view counter without loading the entity, so a page view costs
    /// one UPDATE rather than a read plus a write.
    /// </summary>
    Task IncrementViewCountAsync(int projectId, CancellationToken cancellationToken = default);
}
