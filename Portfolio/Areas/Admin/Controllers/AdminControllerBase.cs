using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Helpers;
using Portfolio.Services;

namespace Portfolio.Areas.Admin.Controllers;

/// <summary>
/// Base for every admin controller. Carries the area and authorization attributes so
/// no screen can be added without them, and holds the flash-message and upload
/// helpers each CRUD controller would otherwise repeat.
/// </summary>
[Area("Admin")]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
public abstract class AdminControllerBase : Controller
{
    /// <summary>Rows per page across the admin tables.</summary>
    protected const int AdminPageSize = 10;

    protected void ShowSuccess(string message) => TempData["Success"] = message;

    protected void ShowError(string message) => TempData["Error"] = message;

    protected void ShowInfo(string message) => TempData["Info"] = message;

    /// <summary>
    /// Saves an upload and returns its web path, or null when no file was supplied.
    /// A rejected file adds a model error and returns null, so callers should test
    /// ModelState afterwards rather than the return value alone.
    /// </summary>
    protected async Task<string?> TryUploadAsync(
        IFileService fileService,
        IFormFile? file,
        string folder,
        string modelStateKey,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return null;
        }

        var result = await fileService.SaveAsync(file, folder, cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(modelStateKey, result.Error!);
            return null;
        }

        return result.WebPath;
    }
}
