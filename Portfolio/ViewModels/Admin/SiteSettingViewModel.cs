using System.ComponentModel.DataAnnotations;
using Portfolio.Models.Entities;

namespace Portfolio.ViewModels.Admin;

public class SiteSettingViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a site title.")]
    [StringLength(120)]
    [Display(Name = "Site title", Description = "Shown in the browser tab and search results.")]
    public string SiteTitle { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Meta keywords", Description = "Comma separated.")]
    public string? MetaKeywords { get; set; }

    [StringLength(200)]
    [Display(Name = "Footer text")]
    public string? FooterText { get; set; }

    [Required]
    [StringLength(20)]
    [RegularExpression("^#(?:[0-9a-fA-F]{3}|[0-9a-fA-F]{6})$",
        ErrorMessage = "Enter a hex colour such as #0d6efd.")]
    [Display(Name = "Accent colour")]
    public string PrimaryColor { get; set; } = "#0d6efd";

    [Display(Name = "Enable the public contact form")]
    public bool EnableContactForm { get; set; }

    [Display(Name = "Enable resume downloads")]
    public bool EnableResumeDownload { get; set; }

    [StringLength(60)]
    [RegularExpression("^$|^G-[A-Z0-9]+$",
        ErrorMessage = "Enter a Google Analytics measurement ID such as G-XXXXXXX.")]
    [Display(Name = "Google Analytics ID")]
    public string? GoogleAnalyticsId { get; set; }

    public static SiteSettingViewModel FromEntity(SiteSetting entity) => new()
    {
        Id = entity.Id,
        SiteTitle = entity.SiteTitle,
        MetaKeywords = entity.MetaKeywords,
        FooterText = entity.FooterText,
        PrimaryColor = entity.PrimaryColor,
        EnableContactForm = entity.EnableContactForm,
        EnableResumeDownload = entity.EnableResumeDownload,
        GoogleAnalyticsId = entity.GoogleAnalyticsId
    };

    public void ApplyTo(SiteSetting entity)
    {
        entity.SiteTitle = SiteTitle.Trim();
        entity.MetaKeywords = MetaKeywords?.Trim();
        entity.FooterText = FooterText?.Trim();
        entity.PrimaryColor = PrimaryColor.Trim();
        entity.EnableContactForm = EnableContactForm;
        entity.EnableResumeDownload = EnableResumeDownload;
        entity.GoogleAnalyticsId = string.IsNullOrWhiteSpace(GoogleAnalyticsId)
            ? null
            : GoogleAnalyticsId.Trim();
    }
}
