using Portfolio.DTOs;
using Portfolio.Helpers;
using Portfolio.Helpers.Validation;
using Portfolio.Repositories;

namespace Portfolio.Services;

/// <summary>
/// Read-side aggregate for the public site. Controllers ask this for finished DTOs
/// instead of assembling several repositories themselves, which keeps the public
/// pages and the generated resume reading from exactly the same source.
/// </summary>
public interface IPortfolioService
{
    Task<ProfileDto?> GetProfileAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SkillCategoryDto>> GetSkillsByCategoryAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SkillDto>> GetFeaturedSkillsAsync(
        int count, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExperienceDto>> GetExperiencesAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EducationDto>> GetEducationsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProjectDto>> GetFeaturedProjectsAsync(
        int count, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CertificationDto>> GetCertificationsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SocialLinkDto>> GetSocialLinksAsync(CancellationToken cancellationToken = default);

    /// <summary>Everything the PDF resume renders, in one call.</summary>
    Task<ResumeDto?> GetResumeDataAsync(CancellationToken cancellationToken = default);
}

public class PortfolioService : IPortfolioService
{
    private readonly IUnitOfWork _unitOfWork;

    public PortfolioService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ProfileDto?> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _unitOfWork.Profiles.GetProfileReadOnlyAsync(cancellationToken);
        return profile?.ToDto();
    }

    public async Task<IReadOnlyList<SkillCategoryDto>> GetSkillsByCategoryAsync(
        CancellationToken cancellationToken = default)
    {
        var categories = await _unitOfWork.SkillCategories.GetWithSkillsAsync(cancellationToken);

        // An empty category would render as a heading with nothing under it.
        return categories.Where(c => c.Skills.Count > 0).Select(c => c.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<SkillDto>> GetFeaturedSkillsAsync(
        int count, CancellationToken cancellationToken = default)
    {
        var skills = await _unitOfWork.Skills.GetFeaturedAsync(count, cancellationToken);
        return skills.Select(s => s.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<ExperienceDto>> GetExperiencesAsync(
        CancellationToken cancellationToken = default)
    {
        var experiences = await _unitOfWork.Experiences.GetOrderedAsync(cancellationToken);
        return experiences.Select(e => e.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<EducationDto>> GetEducationsAsync(
        CancellationToken cancellationToken = default)
    {
        var educations = await _unitOfWork.Educations.GetOrderedAsync(cancellationToken);
        return educations.Select(e => e.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<ProjectDto>> GetFeaturedProjectsAsync(
        int count, CancellationToken cancellationToken = default)
    {
        var projects = await _unitOfWork.Projects.GetFeaturedAsync(count, cancellationToken);
        return projects.Select(p => p.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<CertificationDto>> GetCertificationsAsync(
        CancellationToken cancellationToken = default)
    {
        var certifications = await _unitOfWork.Certifications.GetOrderedAsync(cancellationToken);
        return certifications.Select(c => c.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<SocialLinkDto>> GetSocialLinksAsync(
        CancellationToken cancellationToken = default)
    {
        var links = await _unitOfWork.SocialLinks.GetVisibleAsync(cancellationToken);
        return links.Where(l => SocialUrlAttribute.IsAllowed(l.Url)).Select(l => l.ToDto()).ToList();
    }

    public async Task<ResumeDto?> GetResumeDataAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _unitOfWork.Profiles.GetProfileReadOnlyAsync(cancellationToken);
        if (profile is null)
        {
            return null;
        }

        // Sequential rather than concurrent: these repositories share one DbContext,
        // which does not support overlapping queries.
        var socialLinks = await GetSocialLinksAsync(cancellationToken);
        var skillCategories = await GetSkillsByCategoryAsync(cancellationToken);
        var experiences = await GetExperiencesAsync(cancellationToken);
        var educations = await GetEducationsAsync(cancellationToken);
        var certifications = await GetCertificationsAsync(cancellationToken);

        // The resume lists the highlighted projects only; the full set lives on the site.
        var projects = await GetFeaturedProjectsAsync(4, cancellationToken);

        return new ResumeDto
        {
            Profile = profile.ToDto(),
            SocialLinks = socialLinks,
            SkillCategories = skillCategories,
            Experiences = experiences,
            Educations = educations,
            Projects = projects,
            Certifications = certifications,
            GeneratedAtUtc = DateTime.UtcNow
        };
    }
}
