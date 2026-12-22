using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portfolio.Models.Entities;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

public class SkillsController : AdminControllerBase
{
    private readonly ISkillService _skillService;
    private readonly ISkillCategoryService _categoryService;

    public SkillsController(ISkillService skillService, ISkillCategoryService categoryService)
    {
        _skillService = skillService;
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Skills";

        var results = await _skillService.GetPagedAsync(page, AdminPageSize, search, cancellationToken);

        // The paged query does not include the category, so resolve the names once here.
        var categories = await _categoryService.GetAllAsync(cancellationToken);
        ViewBag.CategoryNames = categories.ToDictionary(c => c.Id, c => c.Name);

        return View(new AdminListViewModel<Skill>
        {
            Page = results,
            SearchTerm = search,
            Title = "Skills",
            ControllerName = "Skills",
            CreateButtonText = "Add skill"
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Add skill";

        var model = new SkillFormViewModel();
        await PopulateCategoriesAsync(model, cancellationToken);

        return View("Form", model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        SkillFormViewModel model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Add skill";

        await ValidateNameAsync(model, null, cancellationToken);
        await ValidateCategoryAsync(model, cancellationToken);

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model, cancellationToken);
            return View("Form", model);
        }

        await _skillService.CreateAsync(model.ToEntity(), cancellationToken);

        ShowSuccess($"\"{model.Name}\" has been added.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var skill = await _skillService.GetByIdAsync(id, cancellationToken);
        if (skill is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit skill";

        var model = SkillFormViewModel.FromEntity(skill);
        await PopulateCategoriesAsync(model, cancellationToken);

        return View("Form", model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id, SkillFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ViewData["Title"] = "Edit skill";

        await ValidateNameAsync(model, id, cancellationToken);
        await ValidateCategoryAsync(model, cancellationToken);

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model, cancellationToken);
            return View("Form", model);
        }

        var skill = await _skillService.GetByIdAsync(id, cancellationToken);
        if (skill is null)
        {
            return NotFound();
        }

        model.ApplyTo(skill);
        await _skillService.UpdateAsync(skill, cancellationToken);

        ShowSuccess($"\"{model.Name}\" has been updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await _skillService.DeleteAsync(id, cancellationToken))
        {
            ShowSuccess("The skill has been deleted.");
        }
        else
        {
            ShowError("That skill no longer exists.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Move(
        int id, bool up, string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        await _skillService.MoveAsync(id, up, cancellationToken);
        return RedirectToAction(nameof(Index), new { search, page });
    }

    private async Task ValidateCategoryAsync(SkillFormViewModel model, CancellationToken cancellationToken)
    {
        if (model.SkillCategoryId > 0
            && await _categoryService.GetByIdAsync(model.SkillCategoryId, cancellationToken) is null)
        {
            ModelState.AddModelError(nameof(model.SkillCategoryId), "Please choose an existing category.");
        }
    }

    private async Task PopulateCategoriesAsync(
        SkillFormViewModel model, CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(cancellationToken);

        model.CategoryOptions = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name,
            Selected = c.Id == model.SkillCategoryId
        });
    }

    /// <summary>Skill names are the labels on the public site; keep them unique.</summary>
    private async Task ValidateNameAsync(
        SkillFormViewModel model, int? excludeId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.Name))
        {
            return;
        }

        if (await _skillService.NameExistsAsync(model.Name.Trim(), excludeId, cancellationToken))
        {
            ModelState.AddModelError(nameof(model.Name), "A skill with that name already exists.");
        }
    }
}
