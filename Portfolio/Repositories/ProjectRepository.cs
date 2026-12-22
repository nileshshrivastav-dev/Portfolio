using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Helpers;
using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<Project?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking()
             .FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished, cancellationToken);

    public Task<bool> SlugExistsAsync(
        string slug, int? excludeId = null, CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking()
             .AnyAsync(p => p.Slug == slug && (excludeId == null || p.Id != excludeId), cancellationToken);

    public async Task<IReadOnlyList<Project>> GetFeaturedAsync(
        int count, CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .Where(p => p.IsPublished && p.IsFeatured)
                   .OrderBy(p => p.DisplayOrder)
                   .ThenByDescending(p => p.Id)
                   .Take(count)
                   .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Project>> GetPublishedAsync(
        CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .Where(p => p.IsPublished)
                   .OrderBy(p => p.DisplayOrder)
                   .ThenByDescending(p => p.Id)
                   .ToListAsync(cancellationToken);

    public async Task<PagedResult<Project>> SearchPublishedAsync(
        string? searchTerm,
        string? technology,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 60);

        var query = DbSet.AsNoTracking().Where(p => p.IsPublished);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(p =>
                p.Title.Contains(term) ||
                p.ShortDescription.Contains(term) ||
                (p.Technologies != null && p.Technologies.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(technology))
        {
            var tech = technology.Trim();
            query = query.Where(p =>
                p.Technologies != null && p.Technologies.Contains(tech));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        pageNumber = Pagination.ClampPage(pageNumber, pageSize, totalCount);

        var items = await query
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Project>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<IReadOnlyList<string>> GetTechnologiesAsync(
        CancellationToken cancellationToken = default)
    {
        // Technologies is a denormalised CSV column, so the split happens in memory.
        // The projection keeps the transfer to one small string column.
        var rows = await DbSet.AsNoTracking()
                              .Where(p => p.IsPublished && p.Technologies != null)
                              .Select(p => p.Technologies!)
                              .ToListAsync(cancellationToken);

        return rows.SelectMany(DateRangeHelper.SplitCsv)
                   .Distinct(StringComparer.OrdinalIgnoreCase)
                   .OrderBy(t => t, StringComparer.OrdinalIgnoreCase)
                   .ToList();
    }

    public Task IncrementViewCountAsync(int projectId, CancellationToken cancellationToken = default) =>
        DbSet.Where(p => p.Id == projectId)
             .ExecuteUpdateAsync(
                 setters => setters.SetProperty(p => p.ViewCount, p => p.ViewCount + 1),
                 cancellationToken);
}
