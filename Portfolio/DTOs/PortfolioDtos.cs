using Portfolio.Models.Enums;

namespace Portfolio.DTOs;

/// <summary>
/// Read models for the public site and the resume generator. Views and the PDF
/// document bind to these rather than to entities, so a schema change never leaks
/// straight into a Razor page.
/// </summary>
public class ProfileDto
{
    public string FullName { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? ShortIntro { get; init; }
    public string? About { get; init; }
    public string Email { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Location { get; init; }
    public string? ProfileImagePath { get; init; }
    public string? ResumeFilePath { get; init; }
    public int YearsOfExperience { get; init; }
    public bool AvailableForHire { get; init; }
    public string? MetaDescription { get; init; }

    /// <summary>Falls back to a bundled placeholder so views never render a broken image.</summary>
    public string ImageOrPlaceholder =>
        string.IsNullOrWhiteSpace(ProfileImagePath) ? "/images/avatar-placeholder.svg" : ProfileImagePath;
}

public class SkillDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public SkillLevel Level { get; init; }
    public int ProficiencyPercent { get; init; }
    public int YearsOfExperience { get; init; }
    public bool IsFeatured { get; init; }
}

public class SkillCategoryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? IconClass { get; init; }
    public IReadOnlyList<SkillDto> Skills { get; init; } = Array.Empty<SkillDto>();
}

public class ExperienceDto
{
    public int Id { get; init; }
    public string CompanyName { get; init; } = string.Empty;
    public string JobTitle { get; init; } = string.Empty;
    public string? Location { get; init; }
    public EmploymentType EmploymentType { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public bool IsCurrent { get; init; }
    public IReadOnlyList<string> Highlights { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> Technologies { get; init; } = Array.Empty<string>();
    public string? CompanyLogoPath { get; init; }
    public string? CompanyUrl { get; init; }
    public string DateRange { get; init; } = string.Empty;
    public string Duration { get; init; } = string.Empty;
}

public class EducationDto
{
    public int Id { get; init; }
    public string Institution { get; init; } = string.Empty;
    public string Degree { get; init; } = string.Empty;
    public string? FieldOfStudy { get; init; }
    public string? Location { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public string? Grade { get; init; }
    public string? Description { get; init; }
    public string DateRange { get; init; } = string.Empty;
}

public class ProjectDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string ShortDescription { get; init; } = string.Empty;
    public string? Description { get; init; }
    public IReadOnlyList<string> Technologies { get; init; } = Array.Empty<string>();
    public string? ImagePath { get; init; }
    public string? GitHubUrl { get; init; }
    public string? LiveDemoUrl { get; init; }
    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public ProjectStatus Status { get; init; }
    public bool IsFeatured { get; init; }
    public int ViewCount { get; init; }

    public string ImageOrPlaceholder =>
        string.IsNullOrWhiteSpace(ImagePath) ? "/images/project-placeholder.svg" : ImagePath;

    /// <summary>Paragraphs of the long description, for views that render prose.</summary>
    public IReadOnlyList<string> DescriptionParagraphs =>
        string.IsNullOrWhiteSpace(Description)
            ? Array.Empty<string>()
            : Description.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

public class CertificationDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string IssuingOrganization { get; init; } = string.Empty;
    public DateOnly IssueDate { get; init; }
    public DateOnly? ExpiryDate { get; init; }
    public string? CredentialId { get; init; }
    public string? CredentialUrl { get; init; }
    public string? BadgeImagePath { get; init; }
    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateOnly.FromDateTime(DateTime.UtcNow);
}

public class SocialLinkDto
{
    public int Id { get; init; }
    public string Platform { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string IconClass { get; init; } = "bi-link-45deg";
}

public class SiteSettingDto
{
    public string SiteTitle { get; init; } = "Portfolio";
    public string? MetaKeywords { get; init; }
    public string? FooterText { get; init; }
    public string PrimaryColor { get; init; } = "#0d6efd";
    public bool EnableContactForm { get; init; }
    public bool EnableResumeDownload { get; init; }
    public string? GoogleAnalyticsId { get; init; }
}

public class ContactMessageDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Subject { get; init; }
    public string Message { get; init; } = string.Empty;
    public bool IsRead { get; init; }
    public bool IsArchived { get; init; }
    public DateTime ReceivedAtUtc { get; init; }

    /// <summary>Trimmed body for the inbox list, so the table stays one line per row.</summary>
    public string Preview =>
        Message.Length <= 90 ? Message : string.Concat(Message.AsSpan(0, 90).ToString().TrimEnd(), "…");
}
