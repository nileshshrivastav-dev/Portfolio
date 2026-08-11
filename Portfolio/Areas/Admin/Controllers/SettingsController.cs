using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

public class SettingsController : AdminControllerBase
{
    private readonly ISiteSettingService _siteSettingService;

    public SettingsController(ISiteSettingService siteSettingService) =>
        _siteSettingService = siteSettingService;

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var settings = await _siteSettingService.GetAsync(cancellationToken);
        if (settings is null)
        {
            ShowError("No settings record was found. Restart the application to seed one.");
            return RedirectToAction("Index", "Dashboard");
        }

        ViewData["Title"] = "Site settings";
        return View(SiteSettingViewModel.FromEntity(settings));
    }

    [HttpPost]
    public async Task<IActionResult> Index(
        SiteSettingViewModel model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Site settings";

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var settings = await _siteSettingService.GetAsync(cancellationToken);
        if (settings is null)
        {
            return NotFound();
        }

        model.ApplyTo(settings);
        await _siteSettingService.UpdateAsync(settings, cancellationToken);

        ShowSuccess("Site settings have been saved.");
        return RedirectToAction(nameof(Index));
    }
}
