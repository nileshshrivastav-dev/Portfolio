using System.ComponentModel.DataAnnotations;
using Portfolio.Models.Entities;
using Portfolio.Helpers.Validation;

namespace Portfolio.ViewModels.Admin;

public class SocialLinkFormViewModel
{
    /// <summary>Platform name to Bootstrap Icons class, used to prefill the icon field.</summary>
    public static readonly IReadOnlyDictionary<string, string> KnownIcons =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["GitHub"] = "bi-github",
            ["LinkedIn"] = "bi-linkedin",
            ["Twitter"] = "bi-twitter-x",
            ["X"] = "bi-twitter-x",
            ["Stack Overflow"] = "bi-stack-overflow",
            ["YouTube"] = "bi-youtube",
            ["Instagram"] = "bi-instagram",
            ["Facebook"] = "bi-facebook",
            ["Medium"] = "bi-medium",
            ["Dev.to"] = "bi-braces",
            ["Email"] = "bi-envelope-fill",
            ["Website"] = "bi-globe2"
        };

    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the platform name.")]
    [StringLength(60)]
    [Display(Name = "Platform")]
    public string Platform { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the URL.")]
    [StringLength(300)]
    [SocialUrl]
    [Display(Name = "URL", Prompt = "https://github.com/your-handle")]
    public string Url { get; set; } = string.Empty;

    [StringLength(60)]
    [Display(Name = "Icon class", Description = "A Bootstrap Icons class, e.g. bi-github.")]
    public string? IconClass { get; set; }

    [Display(Name = "Visible on the site")]
    public bool IsVisible { get; set; } = true;

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    public bool IsEdit => Id > 0;

    public static SocialLinkFormViewModel FromEntity(SocialLink entity) => new()
    {
        Id = entity.Id,
        Platform = entity.Platform,
        Url = entity.Url,
        IconClass = entity.IconClass,
        IsVisible = entity.IsVisible,
        DisplayOrder = entity.DisplayOrder
    };

    public SocialLink ToEntity() => ApplyTo(new SocialLink());

    public SocialLink ApplyTo(SocialLink entity)
    {
        entity.Platform = Platform.Trim();
        entity.Url = Url.Trim();

        // Fall back to a sensible icon for platforms we recognise by name.
        entity.IconClass = !string.IsNullOrWhiteSpace(IconClass)
            ? IconClass.Trim()
            : KnownIcons.GetValueOrDefault(entity.Platform, "bi-link-45deg");

        entity.IsVisible = IsVisible;
        entity.DisplayOrder = DisplayOrder;
        return entity;
    }
}
