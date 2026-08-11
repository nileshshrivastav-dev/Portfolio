using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public interface ISiteSettingRepository : IRepository<SiteSetting>
{
    Task<SiteSetting?> GetSettingsAsync(CancellationToken cancellationToken = default);

    Task<SiteSetting?> GetSettingsReadOnlyAsync(CancellationToken cancellationToken = default);
}
