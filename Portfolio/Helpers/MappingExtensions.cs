using Portfolio.DTOs;
using Portfolio.Models.Entities;

namespace Portfolio.Helpers;

/// <summary>
/// Hand-written entity → DTO mapping. Explicit projections keep the shape of every
/// read model obvious at a glance and avoid a convention-based mapper as a dependency.
/// </summary>
public static class MappingExtensions
{
    public static ProfileDto ToDto(this Profile entity) => new()
    {
        FullName = entity.FullName,
        Title = entity.Title,
        ShortIntro = entity.ShortIntro,
        About = entity.About,
        Email = entity.Email,
        Phone = entity.Phone,
        Location = entity.Location,
        ProfileImagePath = entity.ProfileImagePath,
        ResumeFilePath = entity.ResumeFilePath,
        YearsOfExperience = entity.YearsOfExperience,
        AvailableForHire = entity.AvailableForHire,
        MetaDescription = entity.MetaDescription
    };

    public static SkillDto ToDto(this Skill entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        CategoryName = entity.Category?.Name ?? string.Empty,
        Level = entity.Level,
        ProficiencyPercent = entity.ProficiencyPercent,
        YearsOfExperience = entity.YearsOfExperience,
        IsFeatured = entity.IsFeatured
    };

    public static SkillCategoryDto ToDto(this SkillCategory entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        IconClass = entity.IconClass,
        Skills = entity.Skills
                       .OrderBy(s => s.DisplayOrder)
                       .ThenBy(s => s.Name)
                       .Select(s => new SkillDto
                       {
                           Id = s.Id,
                           Name = s.Name,
                           // Set from the parent: the child's navigation is not loaded here.
                           CategoryName = entity.Name,
                           Level = s.Level,
                           ProficiencyPercent = s.ProficiencyPercent,
                           YearsOfExperience = s.YearsOfExperience,
                           IsFeatured = s.IsFeatured
                       })
                       .ToList()
    };

    public static ExperienceDto ToDto(this Experience entity) => new()
    {
        Id = entity.Id,
        CompanyName = entity.CompanyName,
        JobTitle = entity.JobTitle,
        Location = entity.Location,
        EmploymentType = entity.EmploymentType,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        IsCurrent = entity.IsCurrent,
        Highlights = DateRangeHelper.SplitLines(entity.Description),
        Technologies = DateRangeHelper.SplitCsv(entity.Technologies),
        CompanyLogoPath = entity.CompanyLogoPath,
        CompanyUrl = entity.CompanyUrl,
        DateRange = DateRangeHelper.Format(entity.StartDate, entity.EndDate, entity.IsCurrent),
        Duration = DateRangeHelper.Duration(entity.StartDate, entity.EndDate, entity.IsCurrent)
    };

    public static EducationDto ToDto(this Education entity) => new()
    {
        Id = entity.Id,
        Institution = entity.Institution,
        Degree = entity.Degree,
        FieldOfStudy = entity.FieldOfStudy,
        Location = entity.Location,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        Grade = entity.Grade,
        Description = entity.Description,
        DateRange = DateRangeHelper.Format(entity.StartDate, entity.EndDate)
    };

    public static ProjectDto ToDto(this Project entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Slug = entity.Slug,
        ShortDescription = entity.ShortDescription,
        Description = entity.Description,
        Technologies = DateRangeHelper.SplitCsv(entity.Technologies),
        ImagePath = entity.ImagePath,
        GitHubUrl = entity.GitHubUrl,
        LiveDemoUrl = entity.LiveDemoUrl,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        Status = entity.Status,
        IsFeatured = entity.IsFeatured,
        ViewCount = entity.ViewCount
    };

    public static CertificationDto ToDto(this Certification entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        IssuingOrganization = entity.IssuingOrganization,
        IssueDate = entity.IssueDate,
        ExpiryDate = entity.ExpiryDate,
        CredentialId = entity.CredentialId,
        CredentialUrl = entity.CredentialUrl,
        BadgeImagePath = entity.BadgeImagePath
    };

    public static SocialLinkDto ToDto(this SocialLink entity) => new()
    {
        Id = entity.Id,
        Platform = entity.Platform,
        Url = entity.Url,
        IconClass = string.IsNullOrWhiteSpace(entity.IconClass) ? "bi-link-45deg" : entity.IconClass
    };

    public static SiteSettingDto ToDto(this SiteSetting entity) => new()
    {
        SiteTitle = entity.SiteTitle,
        MetaKeywords = entity.MetaKeywords,
        FooterText = entity.FooterText,
        PrimaryColor = entity.PrimaryColor,
        EnableContactForm = entity.EnableContactForm,
        EnableResumeDownload = entity.EnableResumeDownload,
        GoogleAnalyticsId = entity.GoogleAnalyticsId
    };

    public static ContactMessageDto ToDto(this ContactMessage entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Email = entity.Email,
        Subject = entity.Subject,
        Message = entity.Message,
        IsRead = entity.IsRead,
        IsArchived = entity.IsArchived,
        ReceivedAtUtc = entity.CreatedAtUtc
    };

    public static IReadOnlyList<TOut> ToDtoList<TIn, TOut>(
        this IEnumerable<TIn> source, Func<TIn, TOut> map) => source.Select(map).ToList();
}
