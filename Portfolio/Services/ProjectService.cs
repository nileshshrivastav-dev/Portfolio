using System.Linq.Expressions;
using Portfolio.Helpers;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface IProjectService : IContentService<Project>
{
    Task<int> CountPublishedAsync(CancellationToken cancellationToken = default);

    Task<Project?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

    Task<PagedResult<Project>> SearchPublishedAsync(
        string? searchTerm, string? technology, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetTechnologiesAsync(CancellationToken cancellationToken = default);

    Task IncrementViewCountAsync(int projectId, CancellationToken cancellationToken = default);
}

public class ProjectService : ContentServiceBase<Project>, IProjectService
{
    private readonly IFileService _fileService;

    public ProjectService(
        IUnitOfWork unitOfWork, IFileService fileService, ILogger<ProjectService> logger)
        : base(unitOfWork, logger)
    {
        _fileService = fileService;
    }

    protected override IRepository<Project> Repository => UnitOfWork.Projects;

    public override Task<IReadOnlyList<Project>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.Projects.GetPublishedAsync(cancellationToken);

    protected override Expression<Func<Project, bool>> BuildSearchPredicate(string searchTerm) =>
        p => p.Title.Contains(searchTerm)
          || p.ShortDescription.Contains(searchTerm)
          || (p.Technologies != null && p.Technologies.Contains(searchTerm));

    public Task<int> CountPublishedAsync(CancellationToken cancellationToken = default) =>
        Repository.CountAsync(p => p.IsPublished, cancellationToken);

    public Task<Project?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        UnitOfWork.Projects.GetBySlugAsync(slug, cancellationToken);

    public Task<PagedResult<Project>> SearchPublishedAsync(
        string? searchTerm, string? technology, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default) =>
        UnitOfWork.Projects.SearchPublishedAsync(
            searchTerm, technology, pageNumber, pageSize, cancellationToken);

    public Task<IReadOnlyList<string>> GetTechnologiesAsync(CancellationToken cancellationToken = default) =>
        UnitOfWork.Projects.GetTechnologiesAsync(cancellationToken);

    public Task IncrementViewCountAsync(int projectId, CancellationToken cancellationToken = default) =>
        UnitOfWork.Projects.IncrementViewCountAsync(projectId, cancellationToken);

    public override async Task<int> CreateAsync(
        Project entity, CancellationToken cancellationToken = default)
    {
        entity.Slug = await BuildSlugAsync(entity, null, cancellationToken);
        return await base.CreateAsync(entity, cancellationToken);
    }

    public override async Task UpdateAsync(
        Project entity, CancellationToken cancellationToken = default)
    {
        entity.Slug = await BuildSlugAsync(entity, entity.Id, cancellationToken);
        await base.UpdateAsync(entity, cancellationToken);
    }

    protected override Task OnDeletedAsync(Project entity, CancellationToken cancellationToken)
    {
        _fileService.Delete(entity.ImagePath);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Derives the slug from the title unless the admin typed one, then makes it
    /// unique. Slugs are part of the public URL, so uniqueness is enforced here and
    /// by a unique index rather than left to chance.
    /// </summary>
    private Task<string> BuildSlugAsync(Project entity, int? excludeId, CancellationToken cancellationToken)
    {
        var source = string.IsNullOrWhiteSpace(entity.Slug) ? entity.Title : entity.Slug;

        return SlugHelper.GenerateUniqueAsync(
            source,
            candidate => UnitOfWork.Projects.SlugExistsAsync(candidate, excludeId, cancellationToken));
    }
}
