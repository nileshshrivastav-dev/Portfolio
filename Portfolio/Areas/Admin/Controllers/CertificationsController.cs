using Microsoft.AspNetCore.Mvc;
using Portfolio.Models.Entities;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

public class CertificationsController : AdminControllerBase
{
    private readonly ICertificationService _certificationService;
    private readonly IFileService _fileService;

    public CertificationsController(
        ICertificationService certificationService, IFileService fileService)
    {
        _certificationService = certificationService;
        _fileService = fileService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Certifications";

        var results = await _certificationService.GetPagedAsync(
            page, AdminPageSize, search, cancellationToken);

        return View(new AdminListViewModel<Certification>
        {
            Page = results,
            SearchTerm = search,
            Title = "Certifications",
            ControllerName = "Certifications",
            CreateButtonText = "Add certification"
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add certification";
        return View("Form", new CertificationFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CertificationFormViewModel model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Add certification";

        var badgePath = await TryUploadAsync(
            _fileService, model.Badge, UploadFolders.Certifications,
            nameof(model.Badge), cancellationToken);

        if (!ModelState.IsValid)
        {
            _fileService.Delete(badgePath);
            return View("Form", model);
        }

        var entity = model.ToEntity();
        entity.BadgeImagePath = badgePath;

        await _certificationService.CreateAsync(entity, cancellationToken);

        ShowSuccess($"\"{model.Name}\" has been added.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var certification = await _certificationService.GetByIdAsync(id, cancellationToken);
        if (certification is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit certification";
        return View("Form", CertificationFormViewModel.FromEntity(certification));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id, CertificationFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ViewData["Title"] = "Edit certification";

        var certification = await _certificationService.GetByIdAsync(id, cancellationToken);
        if (certification is null)
        {
            return NotFound();
        }

        model.CurrentBadgePath = certification.BadgeImagePath;

        var badgePath = await TryUploadAsync(
            _fileService, model.Badge, UploadFolders.Certifications,
            nameof(model.Badge), cancellationToken);

        if (!ModelState.IsValid)
        {
            _fileService.Delete(badgePath);
            return View("Form", model);
        }

        var previousBadge = certification.BadgeImagePath;

        model.ApplyTo(certification);

        if (badgePath is not null)
        {
            certification.BadgeImagePath = badgePath;
        }
        else if (model.RemoveBadge)
        {
            certification.BadgeImagePath = null;
        }

        await _certificationService.UpdateAsync(certification, cancellationToken);

        if (certification.BadgeImagePath != previousBadge)
        {
            _fileService.Delete(previousBadge);
        }

        ShowSuccess("The certification has been updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await _certificationService.DeleteAsync(id, cancellationToken))
        {
            ShowSuccess("The certification has been deleted.");
        }
        else
        {
            ShowError("That certification no longer exists.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Move(
        int id, bool up, string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        await _certificationService.MoveAsync(id, up, cancellationToken);
        return RedirectToAction(nameof(Index), new { search, page });
    }
}
