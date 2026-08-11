using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

/// <summary>
/// Edits the single profile row. There is no create or delete — the seeder
/// guarantees the row exists.
/// </summary>
public class ProfileController : AdminControllerBase
{
    private readonly IProfileService _profileService;
    private readonly IFileService _fileService;

    public ProfileController(IProfileService profileService, IFileService fileService)
    {
        _profileService = profileService;
        _fileService = fileService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var profile = await _profileService.GetAsync(cancellationToken);
        if (profile is null)
        {
            ShowError("No profile record was found. Restart the application to seed one.");
            return RedirectToAction("Index", "Dashboard");
        }

        ViewData["Title"] = "Profile";
        return View(ProfileFormViewModel.FromEntity(profile));
    }

    [HttpPost]
    public async Task<IActionResult> Index(
        ProfileFormViewModel model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Profile";

        var profile = await _profileService.GetAsync(cancellationToken);
        if (profile is null)
        {
            return NotFound();
        }

        // Re-populate from the entity so a failed post still renders the current files.
        model.CurrentImagePath = profile.ProfileImagePath;
        model.CurrentResumePath = profile.ResumeFilePath;

        var newImagePath = await TryUploadAsync(
            _fileService, model.ProfileImage, UploadFolders.Profile,
            nameof(model.ProfileImage), cancellationToken);

        var newResumePath = await TryUploadAsync(
            _fileService, model.ResumeFile, UploadFolders.Resumes,
            nameof(model.ResumeFile), cancellationToken);

        if (!ModelState.IsValid)
        {
            // An upload that succeeded before another field failed validation would
            // otherwise be orphaned on disk.
            _fileService.Delete(newImagePath);
            _fileService.Delete(newResumePath);
            return View(model);
        }

        model.ApplyTo(profile);

        var previousImage = profile.ProfileImagePath;
        var previousResume = profile.ResumeFilePath;

        if (newImagePath is not null)
        {
            profile.ProfileImagePath = newImagePath;
        }
        else if (model.RemoveImage)
        {
            profile.ProfileImagePath = null;
        }

        if (newResumePath is not null)
        {
            profile.ResumeFilePath = newResumePath;
        }
        else if (model.RemoveResume)
        {
            profile.ResumeFilePath = null;
        }

        await _profileService.UpdateAsync(profile, cancellationToken);

        // Only remove the old files once the new paths are safely committed.
        if (profile.ProfileImagePath != previousImage)
        {
            _fileService.Delete(previousImage);
        }

        if (profile.ResumeFilePath != previousResume)
        {
            _fileService.Delete(previousResume);
        }

        ShowSuccess("Your profile has been updated.");
        return RedirectToAction(nameof(Index));
    }
}
