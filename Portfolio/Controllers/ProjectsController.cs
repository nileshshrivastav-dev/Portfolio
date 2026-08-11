using Microsoft.AspNetCore.Mvc;
using Portfolio.DTOs;
using Portfolio.Helpers;
using Portfolio.Services;
using Portfolio.ViewModels.Public;

namespace Portfolio.Controllers;

[Route("projects")]
public class ProjectsController : Controller
{
    private const int PageSize = 9;
    private const int RelatedProjectCount = 3;

    private readonly IProjectService _projectService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IProjectService projectService, ILogger<ProjectsController> logger)
    {
        _projectService = projectService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        string? search, string? tech, int page = 1, CancellationToken cancellationToken = default)
    {
        var results = await _projectService.SearchPublishedAsync(
            search, tech, page, PageSize, cancellationToken);

        var model = new ProjectListViewModel
        {
            Projects = results.Map(p => p.ToDto()),
            Technologies = await _projectService.GetTechnologiesAsync(cancellationToken),
            SearchTerm = search,
            SelectedTechnology = tech
        };

        ViewData["Title"] = "Projects";
        return View(model);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug, CancellationToken cancellationToken)
    {
        var project = await _projectService.GetBySlugAsync(slug, cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        // Fire-and-forget would race the response; this is a single cheap UPDATE.
        await _projectService.IncrementViewCountAsync(project.Id, cancellationToken);

        var dto = project.ToDto();

        var model = new ProjectDetailsViewModel
        {
            Project = dto,
            RelatedProjects = await FindRelatedAsync(dto, cancellationToken)
        };

        ViewData["Title"] = project.Title;
        ViewData["MetaDescription"] = project.ShortDescription;

        return View(model);
    }

    /// <summary>
    /// Picks projects sharing the most technologies with the one being viewed, falling
    /// back to the newest published projects when there is no overlap.
    /// </summary>
    private async Task<IReadOnlyList<ProjectDto>> FindRelatedAsync(
        ProjectDto project, CancellationToken cancellationToken)
    {
        var all = await _projectService.GetAllAsync(cancellationToken);

        var candidates = all
            .Where(p => p.Id != project.Id)
            .Select(p => p.ToDto())
            .ToList();

        if (project.Technologies.Count == 0)
        {
            return candidates.Take(RelatedProjectCount).ToList();
        }

        return candidates
            .Select(p => new
            {
                Project = p,
                Overlap = p.Technologies.Count(t =>
                    project.Technologies.Contains(t, StringComparer.OrdinalIgnoreCase))
            })
            .OrderByDescending(x => x.Overlap)
            .ThenByDescending(x => x.Project.Id)
            .Take(RelatedProjectCount)
            .Select(x => x.Project)
            .ToList();
    }
}
