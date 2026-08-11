using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public class ProfileRepository : Repository<Profile>, IProfileRepository
{
    public ProfileRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<Profile?> GetProfileAsync(CancellationToken cancellationToken = default) =>
        DbSet.OrderBy(p => p.Id).FirstOrDefaultAsync(cancellationToken);

    public Task<Profile?> GetProfileReadOnlyAsync(CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking().OrderBy(p => p.Id).FirstOrDefaultAsync(cancellationToken);
}

public class SiteSettingRepository : Repository<SiteSetting>, ISiteSettingRepository
{
    public SiteSettingRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<SiteSetting?> GetSettingsAsync(CancellationToken cancellationToken = default) =>
        DbSet.OrderBy(s => s.Id).FirstOrDefaultAsync(cancellationToken);

    public Task<SiteSetting?> GetSettingsReadOnlyAsync(CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking().OrderBy(s => s.Id).FirstOrDefaultAsync(cancellationToken);
}
