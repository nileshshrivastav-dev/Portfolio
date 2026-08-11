using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.Entities;

public class SocialLink : BaseEntity, IOrderedEntity
{
    /// <summary>Display name, e.g. "GitHub", "LinkedIn", "Stack Overflow".</summary>
    [Required, MaxLength(60)]
    public string Platform { get; set; } = string.Empty;

    [Required, MaxLength(300), Url]
    public string Url { get; set; } = string.Empty;

    /// <summary>Bootstrap Icons class, e.g. "bi-github".</summary>
    [MaxLength(60)]
    public string? IconClass { get; set; }

    public bool IsVisible { get; set; } = true;

    public int DisplayOrder { get; set; }
}
