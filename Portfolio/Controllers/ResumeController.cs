using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.Data;

namespace Portfolio.Controllers;

/// <summary>
/// Serves the resume. The download honours an uploaded file when one exists;
/// otherwise QuestPDF renders a PDF from the live database content.
/// </summary>
[Route("resume")]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class ResumeController : Controller
{
    private readonly IResumeService _resumeService;
    private readonly ISiteSettingService _siteSettingService;
    private readonly ILogger<ResumeController> _logger;

    public ResumeController(
        IResumeService resumeService,
        ISiteSettingService siteSettingService,
        ILogger<ResumeController> logger)
    {
        _resumeService = resumeService;
        _siteSettingService = siteSettingService;
        _logger = logger;
    }

    [HttpGet("download")]
    public async Task<IActionResult> Download(CancellationToken cancellationToken)
    {
        if (!await IsEnabledAsync(cancellationToken))
        {
            return NotFound();
        }

        var resume = await _resumeService.GetDownloadAsync(cancellationToken);
        if (resume is null)
        {
            return NotFound();
        }

        _logger.LogInformation("Served resume download {FileName}.", resume.FileName);

        return File(resume.Content, resume.ContentType, resume.FileName);
    }

    /// <summary>
    /// The generated PDF without a download disposition, so browsers display it inline.
    /// Always renders from the database, even when an uploaded file exists.
    /// </summary>
    [HttpGet("preview")]
    public async Task<IActionResult> Preview(CancellationToken cancellationToken)
    {
        if (!await IsEnabledAsync(cancellationToken))
        {
            return NotFound();
        }

        var resume = await _resumeService.GenerateAsync(cancellationToken);
        if (resume is null)
        {
            return NotFound();
        }

        return File(resume.Content, resume.ContentType);
    }

    private async Task<bool> IsEnabledAsync(CancellationToken cancellationToken)
    {
        var settings = await _siteSettingService.GetDtoAsync(cancellationToken);
        return settings.EnableResumeDownload || User.IsInRole(DbSeeder.AdminRole);
    }
}
