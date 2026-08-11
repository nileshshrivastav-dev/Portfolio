using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public class ExperienceRepository : Repository<Experience>, IExperienceRepository
{
    public ExperienceRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Experience>> GetOrderedAsync(
        CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .OrderBy(e => e.DisplayOrder)
                   .ThenByDescending(e => e.StartDate)
                   .ToListAsync(cancellationToken);

    public Task<Experience?> GetCurrentAsync(CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking()
             .Where(e => e.IsCurrent)
             .OrderByDescending(e => e.StartDate)
             .FirstOrDefaultAsync(cancellationToken);
}

public class EducationRepository : Repository<Education>, IEducationRepository
{
    public EducationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Education>> GetOrderedAsync(
        CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .OrderBy(e => e.DisplayOrder)
                   .ThenByDescending(e => e.StartDate)
                   .ToListAsync(cancellationToken);
}

public class CertificationRepository : Repository<Certification>, ICertificationRepository
{
    public CertificationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Certification>> GetOrderedAsync(
        CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .OrderBy(c => c.DisplayOrder)
                   .ThenByDescending(c => c.IssueDate)
                   .ToListAsync(cancellationToken);
}

public class SocialLinkRepository : Repository<SocialLink>, ISocialLinkRepository
{
    public SocialLinkRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<SocialLink>> GetVisibleAsync(
        CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .Where(s => s.IsVisible)
                   .OrderBy(s => s.DisplayOrder)
                   .ThenBy(s => s.Platform)
                   .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SocialLink>> GetOrderedAsync(
        CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .OrderBy(s => s.DisplayOrder)
                   .ThenBy(s => s.Platform)
                   .ToListAsync(cancellationToken);
}
