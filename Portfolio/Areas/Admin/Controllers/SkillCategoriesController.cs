using Microsoft.AspNetCore.Mvc;
using Portfolio.Models.Entities;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

public class SkillCategoriesController : AdminControllerBase
{
    private readonly ISkillCategoryService _categoryService;

    public SkillCategoriesController(ISkillCategoryService categoryService) =>
        _categoryService = categoryService;

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Skill categories";

        var results = await _categoryService.GetPagedAsync(
            page, AdminPageSize, search, cancellationToken);

        // Used to disable Delete on categories that still hold skills.
        var withSkills = await _categoryService.GetWithSkillsAsync(cancellationToken);
        ViewBag.SkillCounts = withSkills.ToDictionary(c => c.Id, c => c.Skills.Count);

        return View(new AdminListViewModel<SkillCategory>
        {
            Page = results,
            SearchTerm = search,
            Title = "Skill categories",
            ControllerName = "SkillCategories",
            CreateButtonText = "Add category"
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add category";
        return View("Form", new SkillCategoryFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        SkillCategoryFormViewModel model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Add category";

        await ValidateNameAsync(model, null, cancellationToken);

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        await _categoryService.CreateAsync(model.ToEntity(), cancellationToken);

        ShowSuccess($"\"{model.Name}\" has been added.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit category";
        return View("Form", SkillCategoryFormViewModel.FromEntity(category));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id, SkillCategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ViewData["Title"] = "Edit category";

        await ValidateNameAsync(model, id, cancellationToken);

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var category = await _categoryService.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        model.ApplyTo(category);
        await _categoryService.UpdateAsync(category, cancellationToken);

        ShowSuccess($"\"{model.Name}\" has been updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await _categoryService.HasSkillsAsync(id, cancellationToken))
        {
            ShowError("Move or delete the skills in this category before deleting it.");
            return RedirectToAction(nameof(Index));
        }

        if (await _categoryService.DeleteAsync(id, cancellationToken))
        {
            ShowSuccess("The category has been deleted.");
        }
        else
        {
            ShowError("That category no longer exists.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Move(
        int id, bool up, string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        await _categoryService.MoveAsync(id, up, cancellationToken);
        return RedirectToAction(nameof(Index), new { search, page });
    }

    private async Task ValidateNameAsync(SkillCategoryFormViewModel model, int? excludeId,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(model.Name) &&
            await _categoryService.NameExistsAsync(model.Name.Trim(), excludeId, cancellationToken))
        {
            ModelState.AddModelError(nameof(model.Name), "A category with that name already exists.");
        }
    }
}
