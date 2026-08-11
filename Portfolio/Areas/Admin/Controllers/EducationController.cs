using Microsoft.AspNetCore.Mvc;
using Portfolio.Models.Entities;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

public class EducationController : AdminControllerBase
{
    private readonly IEducationService _educationService;

    public EducationController(IEducationService educationService) =>
        _educationService = educationService;

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Education";

        var results = await _educationService.GetPagedAsync(
            page, AdminPageSize, search, cancellationToken);

        return View(new AdminListViewModel<Education>
        {
            Page = results,
            SearchTerm = search,
            Title = "Education",
            ControllerName = "Education",
            CreateButtonText = "Add qualification"
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add qualification";
        return View("Form", new EducationFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        EducationFormViewModel model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Add qualification";

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        await _educationService.CreateAsync(model.ToEntity(), cancellationToken);

        ShowSuccess($"\"{model.Degree}\" has been added.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var education = await _educationService.GetByIdAsync(id, cancellationToken);
        if (education is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit qualification";
        return View("Form", EducationFormViewModel.FromEntity(education));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id, EducationFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ViewData["Title"] = "Edit qualification";

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var education = await _educationService.GetByIdAsync(id, cancellationToken);
        if (education is null)
        {
            return NotFound();
        }

        model.ApplyTo(education);
        await _educationService.UpdateAsync(education, cancellationToken);

        ShowSuccess("The qualification has been updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await _educationService.DeleteAsync(id, cancellationToken))
        {
            ShowSuccess("The qualification has been deleted.");
        }
        else
        {
            ShowError("That qualification no longer exists.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Move(
        int id, bool up, string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        await _educationService.MoveAsync(id, up, cancellationToken);
        return RedirectToAction(nameof(Index), new { search, page });
    }
}
