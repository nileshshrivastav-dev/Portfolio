using System.ComponentModel.DataAnnotations;
using Portfolio.Helpers.Validation;
using Portfolio.Models.Entities;
using Portfolio.Models.Enums;

namespace Portfolio.ViewModels.Admin;

public class ExperienceFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the company name.")]
    [StringLength(150)]
    [Display(Name = "Company")]
    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your job title.")]
    [StringLength(150)]
    [Display(Name = "Job title")]
    public string JobTitle { get; set; } = string.Empty;

    [StringLength(160)]
    [Display(Name = "Location")]
    public string? Location { get; set; }

    [Display(Name = "Employment type")]
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;

    [Required(ErrorMessage = "Please enter a start date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Start date")]
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [DataType(DataType.Date)]
    [Display(Name = "End date")]
    public DateOnly? EndDate { get; set; }

    [Display(Name = "I currently work here")]
    public bool IsCurrent { get; set; }

    [StringLength(4000)]
    [Display(Name = "Responsibilities",
        Description = "One achievement per line. Each line becomes a bullet point.")]
    public string? Description { get; set; }

    [StringLength(500)]
    [Display(Name = "Technologies", Description = "Comma separated, e.g. C#, ASP.NET Core, SQL Server.")]
    public string? Technologies { get; set; }

    [StringLength(300)]
    [Url(ErrorMessage = "Please enter a valid URL.")]
    [Display(Name = "Company website")]
    public string? CompanyUrl { get; set; }

    public string? CurrentLogoPath { get; set; }

    [MaxFileSize(3 * 1024 * 1024)]
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp", ".svg")]
    [Display(Name = "Company logo")]
    public IFormFile? Logo { get; set; }

    [Display(Name = "Remove current logo")]
    public bool RemoveLogo { get; set; }

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    public bool IsEdit => Id > 0;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!IsCurrent && EndDate is null)
        {
            yield return new ValidationResult(
                "Enter an end date, or tick \"I currently work here\".",
                new[] { nameof(EndDate) });
        }

        if (EndDate is not null && EndDate < StartDate)
        {
            yield return new ValidationResult(
                "The end date cannot be before the start date.",
                new[] { nameof(EndDate) });
        }

        if (StartDate > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult(
                "The start date cannot be in the future.",
                new[] { nameof(StartDate) });
        }
    }

    public static ExperienceFormViewModel FromEntity(Experience entity) => new()
    {
        Id = entity.Id,
        CompanyName = entity.CompanyName,
        JobTitle = entity.JobTitle,
        Location = entity.Location,
        EmploymentType = entity.EmploymentType,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        IsCurrent = entity.IsCurrent,
        Description = entity.Description,
        Technologies = entity.Technologies,
        CompanyUrl = entity.CompanyUrl,
        CurrentLogoPath = entity.CompanyLogoPath,
        DisplayOrder = entity.DisplayOrder
    };

    public Experience ToEntity() => ApplyTo(new Experience());

    public Experience ApplyTo(Experience entity)
    {
        entity.CompanyName = CompanyName.Trim();
        entity.JobTitle = JobTitle.Trim();
        entity.Location = Location?.Trim();
        entity.EmploymentType = EmploymentType;
        entity.StartDate = StartDate;
        entity.EndDate = IsCurrent ? null : EndDate;
        entity.IsCurrent = IsCurrent;
        entity.Description = Description?.Trim();
        entity.Technologies = Technologies?.Trim();
        entity.CompanyUrl = CompanyUrl?.Trim();
        entity.DisplayOrder = DisplayOrder;
        return entity;
    }
}
