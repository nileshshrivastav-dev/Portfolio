using System.ComponentModel.DataAnnotations;
using Portfolio.Models.Enums;

namespace Portfolio.Models.Entities;

public class Skill : BaseEntity, IOrderedEntity
{
    [Required, MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    public int SkillCategoryId { get; set; }

    public SkillCategory? Category { get; set; }

    public SkillLevel Level { get; set; } = SkillLevel.Intermediate;

    /// <summary>Drives the width of the proficiency bar on the public Skills page.</summary>
    [Range(0, 100)]
    public int ProficiencyPercent { get; set; }

    [Range(0, 60)]
    public int YearsOfExperience { get; set; }

    /// <summary>Featured skills appear in the home page highlight strip.</summary>
    public bool IsFeatured { get; set; }

    public int DisplayOrder { get; set; }
}
