using System.Linq.Expressions;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface IExperienceService : IContentService<Experience>
{
}

public class ExperienceService : ContentServiceBase<Experience>, IExperienceService
{
    private readonly IFileService _fileService;

    public ExperienceService(
        IUnitOfWork unitOfWork, IFileService fileService, ILogger<ExperienceService> logger)
        : base(unitOfWork, logger)
    {
        _fileService = fileService;
    }

    protected override IRepository<Experience> Repository => UnitOfWork.Experiences;

    public override Task<IReadOnlyList<Experience>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.Experiences.GetOrderedAsync(cancellationToken);

    protected override Expression<Func<Experience, bool>> BuildSearchPredicate(string searchTerm) =>
        e => e.CompanyName.Contains(searchTerm) || e.JobTitle.Contains(searchTerm);

    public override Task<int> CreateAsync(
        Experience entity, CancellationToken cancellationToken = default)
    {
        NormaliseDates(entity);
        return base.CreateAsync(entity, cancellationToken);
    }

    public override Task UpdateAsync(Experience entity, CancellationToken cancellationToken = default)
    {
        NormaliseDates(entity);
        return base.UpdateAsync(entity, cancellationToken);
    }

    protected override Task OnDeletingAsync(Experience entity, CancellationToken cancellationToken)
    {
        _fileService.Delete(entity.CompanyLogoPath);
        return Task.CompletedTask;
    }

    /// <summary>
    /// A current role has no end date. Enforced here rather than in the view model so
    /// the rule holds no matter which caller writes the record.
    /// </summary>
    private static void NormaliseDates(Experience entity)
    {
        if (entity.IsCurrent)
        {
            entity.EndDate = null;
        }
        else if (entity.EndDate is null)
        {
            entity.IsCurrent = true;
        }
    }
}
