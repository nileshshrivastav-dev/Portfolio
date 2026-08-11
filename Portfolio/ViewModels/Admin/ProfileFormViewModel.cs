using System.ComponentModel.DataAnnotations;
using Portfolio.Helpers.Validation;
using Portfolio.Models.Entities;

namespace Portfolio.ViewModels.Admin;

public class ProfileFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(120)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your professional title.")]
    [StringLength(160)]
    [Display(Name = "Professional title", Prompt = "Software Engineer | .NET Developer")]
    public string Title { get; set; } = string.Empty;

    [StringLength(400)]
    [Display(Name = "Short introduction", Description = "One or two lines shown on the home page hero.")]
    public string? ShortIntro { get; set; }

    [StringLength(4000)]
    [Display(Name = "About", Description = "Long-form biography. Separate paragraphs with a blank line.")]
    public string? About { get; set; }

    [Required(ErrorMessage = "Please enter a contact email address.")]
    [EmailAddress]
    [StringLength(200)]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(40)]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }

    [StringLength(160)]
    [Display(Name = "Location")]
    public string? Location { get; set; }

    [Range(0, 60)]
    [Display(Name = "Years of experience")]
    public int YearsOfExperience { get; set; }

    [Display(Name = "Available for hire")]
    public bool AvailableForHire { get; set; }

    [StringLength(300)]
    [Display(Name = "Meta description", Description = "Shown by search engines. Around 155 characters.")]
    public string? MetaDescription { get; set; }

    public string? CurrentImagePath { get; set; }

    [MaxFileSize(3 * 1024 * 1024)]
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp")]
    [Display(Name = "Profile photo")]
    public IFormFile? ProfileImage { get; set; }

    [Display(Name = "Remove current photo")]
    public bool RemoveImage { get; set; }

    public string? CurrentResumePath { get; set; }

    [MaxFileSize(8 * 1024 * 1024)]
    [AllowedExtensions(".pdf", ".doc", ".docx")]
    [Display(Name = "Resume file",
        Description = "Optional. When set, the public download serves this file instead of the generated PDF.")]
    public IFormFile? ResumeFile { get; set; }

    [Display(Name = "Remove uploaded resume")]
    public bool RemoveResume { get; set; }

    public static ProfileFormViewModel FromEntity(Profile entity) => new()
    {
        Id = entity.Id,
        FullName = entity.FullName,
        Title = entity.Title,
        ShortIntro = entity.ShortIntro,
        About = entity.About,
        Email = entity.Email,
        Phone = entity.Phone,
        Location = entity.Location,
        YearsOfExperience = entity.YearsOfExperience,
        AvailableForHire = entity.AvailableForHire,
        MetaDescription = entity.MetaDescription,
        CurrentImagePath = entity.ProfileImagePath,
        CurrentResumePath = entity.ResumeFilePath
    };

    /// <summary>
    /// Copies the editable fields onto the tracked entity. File paths are handled
    /// separately by the controller so uploads and deletes stay in one place.
    /// </summary>
    public void ApplyTo(Profile entity)
    {
        entity.FullName = FullName.Trim();
        entity.Title = Title.Trim();
        entity.ShortIntro = ShortIntro?.Trim();
        entity.About = About?.Trim();
        entity.Email = Email.Trim();
        entity.Phone = Phone?.Trim();
        entity.Location = Location?.Trim();
        entity.YearsOfExperience = YearsOfExperience;
        entity.AvailableForHire = AvailableForHire;
        entity.MetaDescription = MetaDescription?.Trim();
    }
}
