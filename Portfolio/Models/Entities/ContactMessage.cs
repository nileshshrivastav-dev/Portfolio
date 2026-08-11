using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.Entities;

/// <summary>A submission from the public contact form. Never edited, only read/archived.</summary>
public class ContactMessage : BaseEntity
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Subject { get; set; }

    [Required, MaxLength(4000)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public bool IsArchived { get; set; }

    /// <summary>Captured for abuse triage only; never shown on the public site.</summary>
    [MaxLength(64)]
    public string? IpAddress { get; set; }
}
