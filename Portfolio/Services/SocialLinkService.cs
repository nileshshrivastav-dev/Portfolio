using System.Linq.Expressions;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface ISocialLinkService : IContentService<SocialLink>
{
    Task<IReadOnlyList<SocialLink>> GetVisibleAsync(CancellationToken cancellationToken = default);
}

public class SocialLinkService : ContentServiceBase<SocialLink>, ISocialLinkService
{
    public SocialLinkService(IUnitOfWork unitOfWork, ILogger<SocialLinkService> logger)
        : base(unitOfWork, logger)
    {
    }

    protected override IRepository<SocialLink> Repository => UnitOfWork.SocialLinks;

    public override Task<IReadOnlyList<SocialLink>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.SocialLinks.GetOrderedAsync(cancellationToken);

    public Task<IReadOnlyList<SocialLink>> GetVisibleAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.SocialLinks.GetVisibleAsync(cancellationToken);

    protected override Expression<Func<SocialLink, bool>> BuildSearchPredicate(string searchTerm) =>
        s => s.Platform.Contains(searchTerm) || s.Url.Contains(searchTerm);
}
