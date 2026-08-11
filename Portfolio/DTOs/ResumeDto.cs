namespace Portfolio.DTOs;

/// <summary>
/// Everything the PDF resume needs, assembled once by the portfolio service. The
/// QuestPDF document takes this and nothing else, which keeps rendering testable
/// without a database.
/// </summary>
public class ResumeDto
{
    public required ProfileDto Profile { get; init; }

    public IReadOnlyList<SocialLinkDto> SocialLinks { get; init; } = Array.Empty<SocialLinkDto>();

    public IReadOnlyList<SkillCategoryDto> SkillCategories { get; init; } = Array.Empty<SkillCategoryDto>();

    public IReadOnlyList<ExperienceDto> Experiences { get; init; } = Array.Empty<ExperienceDto>();

    public IReadOnlyList<EducationDto> Educations { get; init; } = Array.Empty<EducationDto>();

    public IReadOnlyList<ProjectDto> Projects { get; init; } = Array.Empty<ProjectDto>();

    public IReadOnlyList<CertificationDto> Certifications { get; init; } = Array.Empty<CertificationDto>();

    /// <summary>Rendered into the PDF footer so a printed copy shows its vintage.</summary>
    public DateTime GeneratedAtUtc { get; init; } = DateTime.UtcNow;

    /// <summary>Suggested download name, e.g. "Nilesh_Shrivastav_Resume.pdf".</summary>
    public string FileName =>
        $"{Profile.FullName.Replace(' ', '_')}_Resume.pdf";
}
