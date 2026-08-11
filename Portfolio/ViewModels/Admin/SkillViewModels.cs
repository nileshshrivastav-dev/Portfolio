using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portfolio.Models.Entities;
using Portfolio.Models.Enums;

namespace Portfolio.ViewModels.Admin;

public class SkillFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the skill name.")]
    [StringLength(80)]
    [Display(Name = "Skill")]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category.")]
    [Display(Name = "Category")]
    public int SkillCategoryId { get; set; }

    [Display(Name = "Level")]
    public SkillLevel Level { get; set; } = SkillLevel.Intermediate;

    [Range(0, 100)]
    [Display(Name = "Proficiency (%)")]
    public int ProficiencyPercent { get; set; } = 70;

    [Range(0, 60)]
    [Display(Name = "Years of experience")]
    public int YearsOfExperience { get; set; }

    [Display(Name = "Show on home page")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    public IEnumerable<SelectListItem> CategoryOptions { get; set; } = Array.Empty<SelectListItem>();

    public bool IsEdit => Id > 0;

    public static SkillFormViewModel FromEntity(Skill entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        SkillCategoryId = entity.SkillCategoryId,
        Level = entity.Level,
        ProficiencyPercent = entity.ProficiencyPercent,
        YearsOfExperience = entity.YearsOfExperience,
        IsFeatured = entity.IsFeatured,
        DisplayOrder = entity.DisplayOrder
    };

    public Skill ToEntity() => ApplyTo(new Skill());

    public Skill ApplyTo(Skill entity)
    {
        entity.Name = Name.Trim();
        entity.SkillCategoryId = SkillCategoryId;
        entity.Level = Level;
        entity.ProficiencyPercent = ProficiencyPercent;
        entity.YearsOfExperience = YearsOfExperience;
        entity.IsFeatured = IsFeatured;
        entity.DisplayOrder = DisplayOrder;
        return entity;
    }
}

public class SkillCategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a category name.")]
    [StringLength(80)]
    [Display(Name = "Category name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(60)]
    [Display(Name = "Icon class", Description = "A Bootstrap Icons class, e.g. bi-server.")]
    public string? IconClass { get; set; }

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    public bool IsEdit => Id > 0;

    public static SkillCategoryFormViewModel FromEntity(SkillCategory entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        IconClass = entity.IconClass,
        DisplayOrder = entity.DisplayOrder
    };

    public SkillCategory ToEntity() => ApplyTo(new SkillCategory());

    public SkillCategory ApplyTo(SkillCategory entity)
    {
        entity.Name = Name.Trim();
        entity.IconClass = IconClass?.Trim();
        entity.DisplayOrder = DisplayOrder;
        return entity;
    }
}
