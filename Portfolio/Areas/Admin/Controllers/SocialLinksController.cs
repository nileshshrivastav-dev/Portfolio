using Microsoft.AspNetCore.Mvc;
using Portfolio.Models.Entities;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

public class SocialLinksController : AdminControllerBase
{
    private readonly ISocialLinkService _socialLinkService;

    public SocialLinksController(ISocialLinkService socialLinkService) =>
        _socialLinkService = socialLinkService;

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Social links";

        var results = await _socialLinkService.GetPagedAsync(
            page, AdminPageSize, search, cancellationToken);

        return View(new AdminListViewModel<SocialLink>
        {
            Page = results,
            SearchTerm = search,
            Title = "Social links",
            ControllerName = "SocialLinks",
            CreateButtonText = "Add link"
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add link";
        return View("Form", new SocialLinkFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        SocialLinkFormViewModel model, CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Add link";

        ValidateUrl(model);

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        await _socialLinkService.CreateAsync(model.ToEntity(), cancellationToken);

        ShowSuccess($"The {model.Platform} link has been added.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var link = await _socialLinkService.GetByIdAsync(id, cancellationToken);
        if (link is null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit link";
        return View("Form", SocialLinkFormViewModel.FromEntity(link));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id, SocialLinkFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        ViewData["Title"] = "Edit link";

        ValidateUrl(model);

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var link = await _socialLinkService.GetByIdAsync(id, cancellationToken);
        if (link is null)
        {
            return NotFound();
        }

        model.ApplyTo(link);
        await _socialLinkService.UpdateAsync(link, cancellationToken);

        ShowSuccess("The link has been updated.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await _socialLinkService.DeleteAsync(id, cancellationToken))
        {
            ShowSuccess("The link has been deleted.");
        }
        else
        {
            ShowError("That link no longer exists.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Move(
        int id, bool up, string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        await _socialLinkService.MoveAsync(id, up, cancellationToken);
        return RedirectToAction(nameof(Index), new { search, page });
    }

    /// <summary>
    /// Accepts http(s) and mailto: only. Without this, a javascript: URL entered here
    /// would be rendered as an anchor href on every public page.
    /// </summary>
    private void ValidateUrl(SocialLinkFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Url))
        {
            return;
        }

        var isValid = Uri.TryCreate(model.Url.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp
                || uri.Scheme == Uri.UriSchemeHttps
                || uri.Scheme == Uri.UriSchemeMailto);

        if (!isValid)
        {
            ModelState.AddModelError(
                nameof(model.Url), "Enter an http, https or mailto address.");
        }
    }
}
