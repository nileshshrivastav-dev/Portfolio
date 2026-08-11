using System.ComponentModel.DataAnnotations;
using Portfolio.Models.Enums;

namespace Portfolio.Models.Entities;

public class Project : BaseEntity, IOrderedEntity
{
    [Required, MaxLength(180)]
    public string Title { get; set; } = string.Empty;

    /// <summary>URL segment used by /projects/{slug}. Unique; generated from the title.</summary>
    [Required, MaxLength(200)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(400)]
    public string ShortDescription { get; set; } = string.Empty;

    [MaxLength(6000)]
    public string? Description { get; set; }

    /// <summary>Comma-separated technologies, rendered as badges.</summary>
    [MaxLength(500)]
    public string? Technologies { get; set; }

    [MaxLength(300)]
    public string? ImagePath { get; set; }

    [MaxLength(300)]
    public string? GitHubUrl { get; set; }

    [MaxLength(300)]
    public string? LiveDemoUrl { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Completed;

    /// <summary>Featured projects are surfaced on the home page.</summary>
    public bool IsFeatured { get; set; }

    public bool IsPublished { get; set; } = true;

    public int ViewCount { get; set; }

    public int DisplayOrder { get; set; }
}
