using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.Entities;

/// <summary>Groups skills on the public site, e.g. "Backend", "Frontend", "Databases".</summary>
public class SkillCategory : BaseEntity, IOrderedEntity
{
    [Required, MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Bootstrap Icons class, e.g. "bi-server".</summary>
    [MaxLength(60)]
    public string? IconClass { get; set; }

    public int DisplayOrder { get; set; }

    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
}
