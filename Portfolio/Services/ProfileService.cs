using Portfolio.DTOs;
using Portfolio.Helpers;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface IProfileService
{
    /// <summary>Tracked profile row for the admin edit form.</summary>
    Task<Profile?> GetAsync(CancellationToken cancellationToken = default);

    Task<ProfileDto?> GetDtoAsync(CancellationToken cancellationToken = default);

    Task UpdateAsync(Profile profile, CancellationToken cancellationToken = default);

    /// <summary>
    /// Swaps in a new profile photo and removes the previous file. Pass null to clear.
    /// </summary>
    Task SetProfileImageAsync(string? webPath, CancellationToken cancellationToken = default);

    Task SetResumeFileAsync(string? webPath, CancellationToken cancellationToken = default);
}

public class ProfileService : IProfileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;
    private readonly ILogger<ProfileService> _logger;

    public ProfileService(
        IUnitOfWork unitOfWork, IFileService fileService, ILogger<ProfileService> logger)
    {
        _unitOfWork = unitOfWork;
        _fileService = fileService;
        _logger = logger;
    }

    public Task<Profile?> GetAsync(CancellationToken cancellationToken = default) =>
        _unitOfWork.Profiles.GetProfileAsync(cancellationToken);

    public async Task<ProfileDto?> GetDtoAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _unitOfWork.Profiles.GetProfileReadOnlyAsync(cancellationToken);
        return profile?.ToDto();
    }

    public async Task UpdateAsync(Profile profile, CancellationToken cancellationToken = default)
    {
        _unitOfWork.Profiles.Update(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated profile {ProfileId}.", profile.Id);
    }

    public async Task SetProfileImageAsync(
        string? webPath, CancellationToken cancellationToken = default)
    {
        var profile = await _unitOfWork.Profiles.GetProfileAsync(cancellationToken);
        if (profile is null)
        {
            return;
        }

        var previous = profile.ProfileImagePath;
        profile.ProfileImagePath = webPath;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Delete only after the new path is committed, so a failed save never
        // leaves the profile pointing at a file that no longer exists.
        if (!string.Equals(previous, webPath, StringComparison.OrdinalIgnoreCase))
        {
            _fileService.Delete(previous);
        }
    }

    public async Task SetResumeFileAsync(
        string? webPath, CancellationToken cancellationToken = default)
    {
        var profile = await _unitOfWork.Profiles.GetProfileAsync(cancellationToken);
        if (profile is null)
        {
            return;
        }

        var previous = profile.ResumeFilePath;
        profile.ResumeFilePath = webPath;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.Equals(previous, webPath, StringComparison.OrdinalIgnoreCase))
        {
            _fileService.Delete(previous);
        }
    }
}
