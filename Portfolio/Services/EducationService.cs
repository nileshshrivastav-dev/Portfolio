using System.Linq.Expressions;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface IEducationService : IContentService<Education>
{
}

public class EducationService : ContentServiceBase<Education>, IEducationService
{
    public EducationService(IUnitOfWork unitOfWork, ILogger<EducationService> logger)
        : base(unitOfWork, logger)
    {
    }

    protected override IRepository<Education> Repository => UnitOfWork.Educations;

    public override Task<IReadOnlyList<Education>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.Educations.GetOrderedAsync(cancellationToken);

    protected override Expression<Func<Education, bool>> BuildSearchPredicate(string searchTerm) =>
        e => e.Institution.Contains(searchTerm)
          || e.Degree.Contains(searchTerm)
          || (e.FieldOfStudy != null && e.FieldOfStudy.Contains(searchTerm));
}
