using System.Linq.Expressions;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface ICertificationService : IContentService<Certification>
{
}

public class CertificationService : ContentServiceBase<Certification>, ICertificationService
{
    private readonly IFileService _fileService;

    public CertificationService(
        IUnitOfWork unitOfWork, IFileService fileService, ILogger<CertificationService> logger)
        : base(unitOfWork, logger)
    {
        _fileService = fileService;
    }

    protected override IRepository<Certification> Repository => UnitOfWork.Certifications;

    public override Task<IReadOnlyList<Certification>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.Certifications.GetOrderedAsync(cancellationToken);

    protected override Expression<Func<Certification, bool>> BuildSearchPredicate(string searchTerm) =>
        c => c.Name.Contains(searchTerm) || c.IssuingOrganization.Contains(searchTerm);

    protected override Task OnDeletingAsync(Certification entity, CancellationToken cancellationToken)
    {
        _fileService.Delete(entity.BadgeImagePath);
        return Task.CompletedTask;
    }
}
