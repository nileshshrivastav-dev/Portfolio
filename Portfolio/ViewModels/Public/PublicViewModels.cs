using System.ComponentModel.DataAnnotations;
using Portfolio.DTOs;
using Portfolio.Helpers;

namespace Portfolio.ViewModels.Public;

public class HomeViewModel
{
    public required ProfileDto Profile { get; init; }
    public IReadOnlyList<SocialLinkDto> SocialLinks { get; init; } = Array.Empty<SocialLinkDto>();
    public IReadOnlyList<SkillDto> FeaturedSkills { get; init; } = Array.Empty<SkillDto>();
    public IReadOnlyList<ProjectDto> FeaturedProjects { get; init; } = Array.Empty<ProjectDto>();
    public ExperienceDto? CurrentRole { get; init; }
    public int TotalProjects { get; init; }
    public int TotalSkills { get; init; }
    public bool ResumeDownloadEnabled { get; init; }
}

public class AboutViewModel
{
    public required ProfileDto Profile { get; init; }
    public IReadOnlyList<SocialLinkDto> SocialLinks { get; init; } = Array.Empty<SocialLinkDto>();
    public IReadOnlyList<EducationDto> Educations { get; init; } = Array.Empty<EducationDto>();
    public IReadOnlyList<CertificationDto> Certifications { get; init; } = Array.Empty<CertificationDto>();
    public bool ResumeDownloadEnabled { get; init; }

    public IReadOnlyList<string> AboutParagraphs =>
        string.IsNullOrWhiteSpace(Profile.About)
            ? Array.Empty<string>()
            : Profile.About.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

public class SkillsViewModel
{
    public IReadOnlyList<SkillCategoryDto> Categories { get; init; } = Array.Empty<SkillCategoryDto>();

    public int TotalSkills => Categories.Sum(c => c.Skills.Count);
}

public class ExperienceViewModel
{
    public IReadOnlyList<ExperienceDto> Experiences { get; init; } = Array.Empty<ExperienceDto>();
    public IReadOnlyList<EducationDto> Educations { get; init; } = Array.Empty<EducationDto>();
    public IReadOnlyList<CertificationDto> Certifications { get; init; } = Array.Empty<CertificationDto>();
    public bool ResumeDownloadEnabled { get; init; }
}

public class ProjectListViewModel
{
    public required PagedResult<ProjectDto> Projects { get; init; }
    public IReadOnlyList<string> Technologies { get; init; } = Array.Empty<string>();
    public string? SearchTerm { get; init; }
    public string? SelectedTechnology { get; init; }

    public bool HasFilters =>
        !string.IsNullOrWhiteSpace(SearchTerm) || !string.IsNullOrWhiteSpace(SelectedTechnology);
}

public class ProjectDetailsViewModel
{
    public required ProjectDto Project { get; init; }
    public IReadOnlyList<ProjectDto> RelatedProjects { get; init; } = Array.Empty<ProjectDto>();
}

/// <summary>
/// The public contact form. Includes a honeypot field that real visitors never see
/// and never fill in; a non-empty value means a bot filled the form.
/// </summary>
public class ContactViewModel
{
    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(120, MinimumLength = 2)]
    [Display(Name = "Your name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200)]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Subject")]
    public string? Subject { get; set; }

    [Required(ErrorMessage = "Please enter a message.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "Your message should be at least 10 characters.")]
    [Display(Name = "Message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>Honeypot. Hidden from users via CSS; must stay empty.</summary>
    public string? Website { get; set; }

    public ProfileDto? Profile { get; set; }

    public IReadOnlyList<SocialLinkDto> SocialLinks { get; set; } = Array.Empty<SocialLinkDto>();

    public bool ContactFormEnabled { get; set; } = true;
}
