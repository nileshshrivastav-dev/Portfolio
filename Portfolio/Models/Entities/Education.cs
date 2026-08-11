using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.Entities;

public class Education : BaseEntity, IOrderedEntity
{
    [Required, MaxLength(180)]
    public string Institution { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Degree { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? FieldOfStudy { get; set; }

    [MaxLength(160)]
    public string? Location { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    /// <summary>Free text so it fits GPA, percentage or class-of-degree conventions.</summary>
    [MaxLength(60)]
    public string? Grade { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public int DisplayOrder { get; set; }
}
