using Portfolio.DTOs;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface IDashboardService
{
    Task<DashboardStatistics> GetStatisticsAsync(CancellationToken cancellationToken = default);
}

/// <summary>Counters and recent activity for the admin landing page.</summary>
public record DashboardStatistics
{
    public int SkillCount { get; init; }
    public int SkillCategoryCount { get; init; }
    public int ExperienceCount { get; init; }
    public int EducationCount { get; init; }
    public int ProjectCount { get; init; }
    public int PublishedProjectCount { get; init; }
    public int CertificationCount { get; init; }
    public int SocialLinkCount { get; init; }
    public int UnreadMessageCount { get; init; }
    public int TotalMessageCount { get; init; }
    public int TotalProjectViews { get; init; }

    public IReadOnlyList<ContactMessageDto> RecentMessages { get; init; } =
        Array.Empty<ContactMessageDto>();

    public IReadOnlyList<ProjectDto> MostViewedProjects { get; init; } =
        Array.Empty<ProjectDto>();

    /// <summary>Set when the profile still holds seeded placeholder values.</summary>
    public bool ProfileNeedsAttention { get; init; }
}

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<DashboardStatistics> GetStatisticsAsync(
        CancellationToken cancellationToken = default)
    {
        // Sequential by necessity: all of these share one DbContext.
        var skillCount = await _unitOfWork.Skills.CountAsync(cancellationToken: cancellationToken);
        var categoryCount = await _unitOfWork.SkillCategories.CountAsync(cancellationToken: cancellationToken);
        var experienceCount = await _unitOfWork.Experiences.CountAsync(cancellationToken: cancellationToken);
        var educationCount = await _unitOfWork.Educations.CountAsync(cancellationToken: cancellationToken);
        var projectCount = await _unitOfWork.Projects.CountAsync(cancellationToken: cancellationToken);
        var publishedCount = await _unitOfWork.Projects.CountAsync(p => p.IsPublished, cancellationToken);
        var certificationCount = await _unitOfWork.Certifications.CountAsync(cancellationToken: cancellationToken);
        var socialLinkCount = await _unitOfWork.SocialLinks.CountAsync(cancellationToken: cancellationToken);
        var unreadCount = await _unitOfWork.ContactMessages.GetUnreadCountAsync(cancellationToken);
        var messageCount = await _unitOfWork.ContactMessages.CountAsync(cancellationToken: cancellationToken);

        var recentMessages = await _unitOfWork.ContactMessages.GetRecentAsync(5, cancellationToken);
        var allProjects = await _unitOfWork.Projects.GetAllAsync(cancellationToken);
        var profile = await _unitOfWork.Profiles.GetProfileReadOnlyAsync(cancellationToken);

        return new DashboardStatistics
        {
            SkillCount = skillCount,
            SkillCategoryCount = categoryCount,
            ExperienceCount = experienceCount,
            EducationCount = educationCount,
            ProjectCount = projectCount,
            PublishedProjectCount = publishedCount,
            CertificationCount = certificationCount,
            SocialLinkCount = socialLinkCount,
            UnreadMessageCount = unreadCount,
            TotalMessageCount = messageCount,
            TotalProjectViews = allProjects.Sum(p => p.ViewCount),
            RecentMessages = recentMessages.Select(Helpers.MappingExtensions.ToDto).ToList(),
            MostViewedProjects = allProjects
                .OrderByDescending(p => p.ViewCount)
                .Take(5)
                .Select(Helpers.MappingExtensions.ToDto)
                .ToList(),
            ProfileNeedsAttention = profile is null || string.IsNullOrWhiteSpace(profile.About)
        };
    }
}
