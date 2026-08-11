using System.ComponentModel.DataAnnotations;
using Portfolio.Helpers.Validation;
using Portfolio.Models.Entities;

namespace Portfolio.ViewModels.Admin;

public class CertificationFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the certification name.")]
    [StringLength(200)]
    [Display(Name = "Certification")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the issuing organisation.")]
    [StringLength(180)]
    [Display(Name = "Issued by")]
    public string IssuingOrganization { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the issue date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Issue date")]
    public DateOnly IssueDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [DataType(DataType.Date)]
    [Display(Name = "Expiry date", Description = "Leave blank if the credential does not expire.")]
    public DateOnly? ExpiryDate { get; set; }

    [StringLength(120)]
    [Display(Name = "Credential ID")]
    public string? CredentialId { get; set; }

    [StringLength(300)]
    [Url(ErrorMessage = "Please enter a valid URL.")]
    [Display(Name = "Credential URL")]
    public string? CredentialUrl { get; set; }

    public string? CurrentBadgePath { get; set; }

    [MaxFileSize(3 * 1024 * 1024)]
    [AllowedExtensions(".jpg", ".jpeg", ".png", ".webp", ".svg")]
    [Display(Name = "Badge image")]
    public IFormFile? Badge { get; set; }

    [Display(Name = "Remove current badge")]
    public bool RemoveBadge { get; set; }

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    public bool IsEdit => Id > 0;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExpiryDate is not null && ExpiryDate < IssueDate)
        {
            yield return new ValidationResult(
                "The expiry date cannot be before the issue date.",
                new[] { nameof(ExpiryDate) });
        }
    }

    public static CertificationFormViewModel FromEntity(Certification entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        IssuingOrganization = entity.IssuingOrganization,
        IssueDate = entity.IssueDate,
        ExpiryDate = entity.ExpiryDate,
        CredentialId = entity.CredentialId,
        CredentialUrl = entity.CredentialUrl,
        CurrentBadgePath = entity.BadgeImagePath,
        DisplayOrder = entity.DisplayOrder
    };

    public Certification ToEntity() => ApplyTo(new Certification());

    public Certification ApplyTo(Certification entity)
    {
        entity.Name = Name.Trim();
        entity.IssuingOrganization = IssuingOrganization.Trim();
        entity.IssueDate = IssueDate;
        entity.ExpiryDate = ExpiryDate;
        entity.CredentialId = CredentialId?.Trim();
        entity.CredentialUrl = CredentialUrl?.Trim();
        entity.DisplayOrder = DisplayOrder;
        return entity;
    }
}
