using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public class SkillRepository : Repository<Skill>, ISkillRepository
{
    public SkillRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Skill>> GetAllWithCategoryAsync(
        CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .Include(s => s.Category)
                   .OrderBy(s => s.Category!.DisplayOrder)
                   .ThenBy(s => s.DisplayOrder)
                   .ThenBy(s => s.Name)
                   .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Skill>> GetFeaturedAsync(
        int count, CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .Include(s => s.Category)
                   .Where(s => s.IsFeatured)
                   .OrderBy(s => s.DisplayOrder)
                   .ThenByDescending(s => s.ProficiencyPercent)
                   .Take(count)
                   .ToListAsync(cancellationToken);

    public Task<bool> NameExistsAsync(
        string name, int? excludeId = null, CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking()
             .AnyAsync(s => s.Name == name && (excludeId == null || s.Id != excludeId), cancellationToken);
}

public class SkillCategoryRepository : Repository<SkillCategory>, ISkillCategoryRepository
{
    public SkillCategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<SkillCategory>> GetWithSkillsAsync(
        CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .Include(c => c.Skills.OrderBy(s => s.DisplayOrder).ThenBy(s => s.Name))
                   .OrderBy(c => c.DisplayOrder)
                   .ThenBy(c => c.Name)
                   .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SkillCategory>> GetOrderedAsync(
        CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .OrderBy(c => c.DisplayOrder)
                   .ThenBy(c => c.Name)
                   .ToListAsync(cancellationToken);

    public Task<bool> HasSkillsAsync(int categoryId, CancellationToken cancellationToken = default) =>
        Context.Skills.AsNoTracking()
                      .AnyAsync(s => s.SkillCategoryId == categoryId, cancellationToken);
}
