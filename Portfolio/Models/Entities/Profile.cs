using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.Entities;

/// <summary>
/// The portfolio owner's profile. This table holds exactly one row — the seeder
/// creates it and the admin panel edits it, so there is no create/delete flow.
/// </summary>
public class Profile : BaseEntity
{
    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Professional title, e.g. "Software Engineer | .NET Developer".</summary>
    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    /// <summary>One or two lines shown under the name on the home hero.</summary>
    [MaxLength(400)]
    public string? ShortIntro { get; set; }

    /// <summary>Long-form biography rendered on the About page.</summary>
    [MaxLength(4000)]
    public string? About { get; set; }

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Phone, MaxLength(40)]
    public string? Phone { get; set; }

    [MaxLength(160)]
    public string? Location { get; set; }

    /// <summary>Web path (e.g. /uploads/profile/me.jpg) of the profile photo.</summary>
    [MaxLength(300)]
    public string? ProfileImagePath { get; set; }

    /// <summary>
    /// Optional hand-authored resume. When set, the public Download Resume button
    /// serves this file instead of the QuestPDF-generated one.
    /// </summary>
    [MaxLength(300)]
    public string? ResumeFilePath { get; set; }

    public int YearsOfExperience { get; set; }

    public bool AvailableForHire { get; set; } = true;

    [MaxLength(300)]
    public string? MetaDescription { get; set; }
}
