using System.ComponentModel.DataAnnotations;
using Portfolio.Models.Enums;

namespace Portfolio.Models.Entities;

public class Experience : BaseEntity, IOrderedEntity
{
    [Required, MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string JobTitle { get; set; } = string.Empty;

    [MaxLength(160)]
    public string? Location { get; set; }

    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;

    public DateOnly StartDate { get; set; }

    /// <summary>Null while <see cref="IsCurrent"/> is true.</summary>
    public DateOnly? EndDate { get; set; }

    public bool IsCurrent { get; set; }

    /// <summary>Newline-separated bullet points describing the role.</summary>
    [MaxLength(4000)]
    public string? Description { get; set; }

    /// <summary>Comma-separated technologies, e.g. "C#, ASP.NET Core, SQL Server".</summary>
    [MaxLength(500)]
    public string? Technologies { get; set; }

    [MaxLength(300)]
    public string? CompanyLogoPath { get; set; }

    [MaxLength(300)]
    public string? CompanyUrl { get; set; }

    public int DisplayOrder { get; set; }
}
