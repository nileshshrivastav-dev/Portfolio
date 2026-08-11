using Microsoft.AspNetCore.Mvc;
using Portfolio.Models.Entities;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

public class ExperiencesController : AdminControllerBase
{
    private readonly IExperienceService _experienceService;
    private readonly IFileService _fileService;

    public ExperiencesController(IExperienceService experienceService, IFileService fileService)
    {
        _experienceService = experienceService;
        _fileService = fileService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Work experience";

        var results = await _experienceService.GetPagedAsync(
            page, AdminPageSize, search, cancellationToken);

        return View(new AdminListViewModel<Experience>
        {
            Page = results,
            SearchTerm = search,
            Title = "Work experience",
            ControllerName = "Experiences",
            CreateButtonText = "Add role"
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add role";
        return View("Form", new ExperienceFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        ExperienceFormViewModel model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Add role";

        var logoPath = await TryUploadAsync(
            _fileService, model.Logo, UploadFolders.Companies, nameof(model.Logo), cancellationToken);

        if (!ModelState.IsValid)
        {
            _fileService.Delete(logoPath);
            return View("Form", model);
        }

        var entity = model.ToEntity();
        entity.CompanyLogoPath = logoPath;

        await _experienceService.CreateAsync(entity, cancellationToken);

        ShowSuccess($"\"{model.JobTitle}\" at {model.CompanyName} has been added.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var experience = await _experienceService.GetByIdAsync(id, cancellationToken);
        if (experience is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit role";
        return View("Form", ExperienceFormViewModel.FromEntity(experience));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id, ExperienceFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ViewData["Title"] = "Edit role";

        var experience = await _experienceService.GetByIdAsync(id, cancellationToken);
        if (experience is null)
        {
            return NotFound();
        }

        model.CurrentLogoPath = experience.CompanyLogoPath;

        var logoPath = await TryUploadAsync(
            _fileService, model.Logo, UploadFolders.Companies, nameof(model.Logo), cancellationToken);

        if (!ModelState.IsValid)
        {
            _fileService.Delete(logoPath);
            return View("Form", model);
        }

        var previousLogo = experience.CompanyLogoPath;

        model.ApplyTo(experience);

        if (logoPath is not null)
        {
            experience.CompanyLogoPath = logoPath;
        }
        else if (model.RemoveLogo)
        {
            experience.CompanyLogoPath = null;
        }

        await _experienceService.UpdateAsync(experience, cancellationToken);

        if (experience.CompanyLogoPath != previousLogo)
        {
            _fileService.Delete(previousLogo);
        }

        ShowSuccess("The role has been updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await _experienceService.DeleteAsync(id, cancellationToken))
        {
            ShowSuccess("The role has been deleted.");
        }
        else
        {
            ShowError("That role no longer exists.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Move(
        int id, bool up, string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        await _experienceService.MoveAsync(id, up, cancellationToken);
        return RedirectToAction(nameof(Index), new { search, page });
    }
}
