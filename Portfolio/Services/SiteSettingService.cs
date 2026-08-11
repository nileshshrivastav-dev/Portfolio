using Microsoft.Extensions.Caching.Memory;
using Portfolio.DTOs;
using Portfolio.Helpers;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface ISiteSettingService
{
    Task<SiteSetting?> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Cached read used by the layout on every request. Never returns null — an
    /// unseeded database falls back to defaults so the site still renders.
    /// </summary>
    Task<SiteSettingDto> GetDtoAsync(CancellationToken cancellationToken = default);

    Task UpdateAsync(SiteSetting settings, CancellationToken cancellationToken = default);
}

public class SiteSettingService : ISiteSettingService
{
    private const string CacheKey = "site-settings";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMemoryCache _cache;
    private readonly ILogger<SiteSettingService> _logger;

    public SiteSettingService(
        IUnitOfWork unitOfWork, IMemoryCache cache, ILogger<SiteSettingService> logger)
    {
        _unitOfWork = unitOfWork;
        _cache = cache;
        _logger = logger;
    }

    public Task<SiteSetting?> GetAsync(CancellationToken cancellationToken = default) =>
        _unitOfWork.SiteSettings.GetSettingsAsync(cancellationToken);

    public async Task<SiteSettingDto> GetDtoAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CacheKey, out SiteSettingDto? cached) && cached is not null)
        {
            return cached;
        }

        var entity = await _unitOfWork.SiteSettings.GetSettingsReadOnlyAsync(cancellationToken);
        var dto = entity?.ToDto() ?? new SiteSettingDto
        {
            EnableContactForm = true,
            EnableResumeDownload = true
        };

        _cache.Set(CacheKey, dto, CacheDuration);
        return dto;
    }

    public async Task UpdateAsync(SiteSetting settings, CancellationToken cancellationToken = default)
    {
        _unitOfWork.SiteSettings.Update(settings);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // The layout reads these on every request; drop the cache so an edit shows immediately.
        _cache.Remove(CacheKey);

        _logger.LogInformation("Updated site settings.");
    }
}
