using Portfolio.Data;

namespace Portfolio.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    // Repositories are created on first use — a request that only reads projects
    // should not pay to construct nine other repositories.
    private IProfileRepository? _profiles;
    private ISiteSettingRepository? _siteSettings;
    private ISkillRepository? _skills;
    private ISkillCategoryRepository? _skillCategories;
    private IExperienceRepository? _experiences;
    private IEducationRepository? _educations;
    private IProjectRepository? _projects;
    private ICertificationRepository? _certifications;
    private ISocialLinkRepository? _socialLinks;
    private IContactMessageRepository? _contactMessages;

    public UnitOfWork(ApplicationDbContext context) => _context = context;

    public IProfileRepository Profiles => _profiles ??= new ProfileRepository(_context);

    public ISiteSettingRepository SiteSettings => _siteSettings ??= new SiteSettingRepository(_context);

    public ISkillRepository Skills => _skills ??= new SkillRepository(_context);

    public ISkillCategoryRepository SkillCategories =>
        _skillCategories ??= new SkillCategoryRepository(_context);

    public IExperienceRepository Experiences => _experiences ??= new ExperienceRepository(_context);

    public IEducationRepository Educations => _educations ??= new EducationRepository(_context);

    public IProjectRepository Projects => _projects ??= new ProjectRepository(_context);

    public ICertificationRepository Certifications =>
        _certifications ??= new CertificationRepository(_context);

    public ISocialLinkRepository SocialLinks => _socialLinks ??= new SocialLinkRepository(_context);

    public IContactMessageRepository ContactMessages =>
        _contactMessages ??= new ContactMessageRepository(_context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    // The DbContext itself is owned by the DI container (scoped per request); this
    // only releases the unit of work's own reference to it.
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
