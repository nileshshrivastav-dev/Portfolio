using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.Entities;

public class Certification : BaseEntity, IOrderedEntity
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(180)]
    public string IssuingOrganization { get; set; } = string.Empty;

    public DateOnly IssueDate { get; set; }

    /// <summary>Null means the credential does not expire.</summary>
    public DateOnly? ExpiryDate { get; set; }

    [MaxLength(120)]
    public string? CredentialId { get; set; }

    [MaxLength(300)]
    public string? CredentialUrl { get; set; }

    [MaxLength(300)]
    public string? BadgeImagePath { get; set; }

    public int DisplayOrder { get; set; }
}
