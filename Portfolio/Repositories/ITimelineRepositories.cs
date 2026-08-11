using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

/// <summary>
/// The three date-ordered sections of the CV. Each exposes the same "give me the
/// list in the order the owner arranged it" read used by the public site and the
/// resume generator.
/// </summary>
public interface IExperienceRepository : IRepository<Experience>
{
    Task<IReadOnlyList<Experience>> GetOrderedAsync(CancellationToken cancellationToken = default);

    Task<Experience?> GetCurrentAsync(CancellationToken cancellationToken = default);
}

public interface IEducationRepository : IRepository<Education>
{
    Task<IReadOnlyList<Education>> GetOrderedAsync(CancellationToken cancellationToken = default);
}

public interface ICertificationRepository : IRepository<Certification>
{
    Task<IReadOnlyList<Certification>> GetOrderedAsync(CancellationToken cancellationToken = default);
}

public interface ISocialLinkRepository : IRepository<SocialLink>
{
    Task<IReadOnlyList<SocialLink>> GetVisibleAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SocialLink>> GetOrderedAsync(CancellationToken cancellationToken = default);
}
