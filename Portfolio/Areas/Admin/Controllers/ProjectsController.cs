using Microsoft.AspNetCore.Mvc;
using Portfolio.Models.Entities;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

public class ProjectsController : AdminControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IFileService _fileService;

    public ProjectsController(IProjectService projectService, IFileService fileService)
    {
        _projectService = projectService;
        _fileService = fileService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Projects";

        var results = await _projectService.GetPagedAsync(
            page, AdminPageSize, search, cancellationToken);

        return View(new AdminListViewModel<Project>
        {
            Page = results,
            SearchTerm = search,
            Title = "Projects",
            ControllerName = "Projects",
            CreateButtonText = "Add project"
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add project";
        return View("Form", new ProjectFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        ProjectFormViewModel model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Add project";

        var imagePath = await TryUploadAsync(
            _fileService, model.CoverImage, UploadFolders.Projects,
            nameof(model.CoverImage), cancellationToken);

        if (!ModelState.IsValid)
        {
            _fileService.Delete(imagePath);
            return View("Form", model);
        }

        var entity = model.ToEntity();
        entity.ImagePath = imagePath;

        await _projectService.CreateAsync(entity, cancellationToken);

        ShowSuccess($"\"{model.Title}\" has been added.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var project = await _projectService.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit project";
        return View("Form", ProjectFormViewModel.FromEntity(project));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id, ProjectFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ViewData["Title"] = "Edit project";

        var project = await _projectService.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        model.CurrentImagePath = project.ImagePath;

        var imagePath = await TryUploadAsync(
            _fileService, model.CoverImage, UploadFolders.Projects,
            nameof(model.CoverImage), cancellationToken);

        if (!ModelState.IsValid)
        {
            _fileService.Delete(imagePath);
            return View("Form", model);
        }

        var previousImage = project.ImagePath;

        model.ApplyTo(project);

        if (imagePath is not null)
        {
            project.ImagePath = imagePath;
        }
        else if (model.RemoveImage)
        {
            project.ImagePath = null;
        }

        await _projectService.UpdateAsync(project, cancellationToken);

        if (project.ImagePath != previousImage)
        {
            _fileService.Delete(previousImage);
        }

        ShowSuccess($"\"{project.Title}\" has been updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await _projectService.DeleteAsync(id, cancellationToken))
        {
            ShowSuccess("The project has been deleted.");
        }
        else
        {
            ShowError("That project no longer exists.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Move(
        int id, bool up, string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        await _projectService.MoveAsync(id, up, cancellationToken);
        return RedirectToAction(nameof(Index), new { search, page });
    }
}
