using System.ComponentModel.DataAnnotations;
using Portfolio.Helpers.Validation;
using Portfolio.Models.Entities;
using Portfolio.Models.Enums;

namespace Portfolio.ViewModels.Admin;

public class ProjectFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a project title.")]
    [StringLength(180)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    [RegularExpression(@"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "Use lowercase letters, numbers and hyphens only.")]
    [Display(Name = "URL slug", Description = "Leave blank to generate one from the title.")]
    public string? Slug { get; set; }

    [Required(ErrorMessage = "Please enter a short description.")]
    [StringLength(400)]
    [Display(Name = "Short description", Description = "Shown on project cards. Keep it to one or two lines.")]
    public string ShortDescription { get; set; } = string.Empty;

    [StringLength(6000)]
    [Display(Name = "Full description", Description = "Separate paragraphs with a blank line.")]
    public string? Description { get; set; }

    [StringLength(500)]
    [Display(Name = "Technologies", Description = "Comma separated, e.g. ASP.NET Core, EF Core, SQL Server.")]
    public string? Technologies { get; set; }

    [StringLength(300)]
    [Url(ErrorMessage = "Please enter a valid URL.")]
    [Display(Name = "Source code URL")]
    public string? GitHubUrl { get; set; }

    [StringLength(300)]
    [Url(ErrorMessage = "Please enter a valid URL.")]
    [Display(Name = "Live demo URL")]
    public string? LiveDemoUrl { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Start date")]
    public DateOnly? StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "End date")]
    public DateOnly? EndDate { get; set; }

    [Display(Name = "Status")]
    public ProjectStatus Status { get; set; } = ProjectStatus.Completed;

    [Display(Name = "Feature on home page")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Published")]
    public bool IsPublished { get; set; } = true;

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    public string? CurrentImagePath { get; set; }

    [MaxFileSize(3 * 1024 * 1024)]
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp")]
    [Display(Name = "Cover image")]
    public IFormFile? CoverImage { get; set; }

    [Display(Name = "Remove current image")]
    public bool RemoveImage { get; set; }

    public int ViewCount { get; set; }

    public bool IsEdit => Id > 0;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate is not null && EndDate is not null && EndDate < StartDate)
        {
            yield return new ValidationResult(
                "The end date cannot be before the start date.",
                new[] { nameof(EndDate) });
        }
    }

    public static ProjectFormViewModel FromEntity(Project entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Slug = entity.Slug,
        ShortDescription = entity.ShortDescription,
        Description = entity.Description,
        Technologies = entity.Technologies,
        GitHubUrl = entity.GitHubUrl,
        LiveDemoUrl = entity.LiveDemoUrl,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        Status = entity.Status,
        IsFeatured = entity.IsFeatured,
        IsPublished = entity.IsPublished,
        DisplayOrder = entity.DisplayOrder,
        CurrentImagePath = entity.ImagePath,
        ViewCount = entity.ViewCount
    };

    public Project ToEntity() => ApplyTo(new Project());

    public Project ApplyTo(Project entity)
    {
        entity.Title = Title.Trim();
        // Blank means "derive from the title"; the service owns that and uniqueness.
        entity.Slug = Slug?.Trim() ?? string.Empty;
        entity.ShortDescription = ShortDescription.Trim();
        entity.Description = Description?.Trim();
        entity.Technologies = Technologies?.Trim();
        entity.GitHubUrl = GitHubUrl?.Trim();
        entity.LiveDemoUrl = LiveDemoUrl?.Trim();
        entity.StartDate = StartDate;
        entity.EndDate = EndDate;
        entity.Status = Status;
        entity.IsFeatured = IsFeatured;
        entity.IsPublished = IsPublished;
        entity.DisplayOrder = DisplayOrder;
        return entity;
    }
}
