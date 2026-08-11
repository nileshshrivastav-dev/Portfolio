using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.Entities;

/// <summary>
/// Site-wide presentation and SEO settings. Like <see cref="Profile"/>, this is a
/// single-row table owned by the admin panel.
/// </summary>
public class SiteSetting : BaseEntity
{
    [Required, MaxLength(120)]
    public string SiteTitle { get; set; } = "Portfolio";

    [MaxLength(300)]
    public string? MetaKeywords { get; set; }

    [MaxLength(200)]
    public string? FooterText { get; set; }

    /// <summary>Hex colour used as the site accent, e.g. "#0d6efd".</summary>
    [MaxLength(20)]
    public string PrimaryColor { get; set; } = "#0d6efd";

    public bool EnableContactForm { get; set; } = true;

    /// <summary>When false, the public Download Resume buttons are hidden.</summary>
    public bool EnableResumeDownload { get; set; } = true;

    [MaxLength(60)]
    public string? GoogleAnalyticsId { get; set; }
}
