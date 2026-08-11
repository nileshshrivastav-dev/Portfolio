namespace Portfolio.Repositories;

/// <summary>
/// Single entry point to every repository, sharing one DbContext and therefore one
/// change tracker. Services depend on this rather than on individual repositories so
/// a multi-entity operation commits atomically.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    IProfileRepository Profiles { get; }
    ISiteSettingRepository SiteSettings { get; }
    ISkillRepository Skills { get; }
    ISkillCategoryRepository SkillCategories { get; }
    IExperienceRepository Experiences { get; }
    IEducationRepository Educations { get; }
    IProjectRepository Projects { get; }
    ICertificationRepository Certifications { get; }
    ISocialLinkRepository SocialLinks { get; }
    IContactMessageRepository ContactMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
