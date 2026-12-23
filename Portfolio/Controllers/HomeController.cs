using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels.Public;

namespace Portfolio.Controllers;

/// <summary>The anonymous public site: hero, about, skills, experience and contact.</summary>
public class HomeController : Controller
{

    private readonly IPortfolioService _portfolioService;
    private readonly ISiteSettingService _siteSettingService;
    private readonly IContactService _contactService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        IPortfolioService portfolioService,
        ISiteSettingService siteSettingService,
        IContactService contactService,
        ILogger<HomeController> logger)
    {
        _portfolioService = portfolioService;
        _siteSettingService = siteSettingService;
        _contactService = contactService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var resume = await _portfolioService.GetResumeDataAsync(cancellationToken);
        if (resume is null)
        {
            // Only reachable if the seeder has not run against this database.
            return View("NotConfigured");
        }

        var settings = await _siteSettingService.GetDtoAsync(cancellationToken);

        var model = new HomeViewModel
        {
            Resume = resume,
            ResumeDownloadEnabled = settings.EnableResumeDownload
        };

        ViewData["MetaDescription"] = resume.Profile.MetaDescription;
        return View(model);
    }

    [HttpGet("about")]
    public async Task<IActionResult> About(CancellationToken cancellationToken)
    {
        var profile = await _portfolioService.GetProfileAsync(cancellationToken);
        if (profile is null)
        {
            return View("NotConfigured");
        }

        var settings = await _siteSettingService.GetDtoAsync(cancellationToken);

        var model = new AboutViewModel
        {
            Profile = profile,
            SocialLinks = await _portfolioService.GetSocialLinksAsync(cancellationToken),
            Educations = await _portfolioService.GetEducationsAsync(cancellationToken),
            Certifications = await _portfolioService.GetCertificationsAsync(cancellationToken),
            ResumeDownloadEnabled = settings.EnableResumeDownload
        };

        ViewData["Title"] = "About";
        return View(model);
    }

    [HttpGet("skills")]
    public async Task<IActionResult> Skills(CancellationToken cancellationToken)
    {
        var model = new SkillsViewModel
        {
            Categories = await _portfolioService.GetSkillsByCategoryAsync(cancellationToken)
        };

        ViewData["Title"] = "Skills";
        return View(model);
    }

    [HttpGet("experience")]
    public async Task<IActionResult> Experience(CancellationToken cancellationToken)
    {
        var settings = await _siteSettingService.GetDtoAsync(cancellationToken);

        var model = new ExperienceViewModel
        {
            Experiences = await _portfolioService.GetExperiencesAsync(cancellationToken),
            Educations = await _portfolioService.GetEducationsAsync(cancellationToken),
            Certifications = await _portfolioService.GetCertificationsAsync(cancellationToken),
            ResumeDownloadEnabled = settings.EnableResumeDownload
        };

        ViewData["Title"] = "Experience";
        return View(model);
    }

    [HttpGet("contact")]
    public async Task<IActionResult> Contact(CancellationToken cancellationToken)
    {
        var model = new ContactViewModel();
        await PopulateContactAsync(model, cancellationToken);

        ViewData["Title"] = "Contact";
        return View(model);
    }

    [HttpPost("contact")]
    public async Task<IActionResult> Contact(ContactViewModel model, CancellationToken cancellationToken)
    {
        var settings = await _siteSettingService.GetDtoAsync(cancellationToken);

        if (!settings.EnableContactForm)
        {
            return BadRequest();
        }

        // The honeypot is invisible to people, so anything in it came from a bot.
        // Answer with the normal success message rather than an error, which would
        // tell the bot how to get past it.
        if (!string.IsNullOrWhiteSpace(model.Website))
        {
            _logger.LogInformation("Discarded a contact submission that filled the honeypot field.");
            TempData["Success"] = "Thank you — your message has been sent.";
            return RedirectToAction(nameof(Contact));
        }

        if (!ModelState.IsValid)
        {
            await PopulateContactAsync(model, cancellationToken);
            ViewData["Title"] = "Contact";
            return View(model);
        }

        var result = await _contactService.SubmitAsync(
            model.Name,
            model.Email,
            model.Subject,
            model.Message,
            HttpContext.Connection.RemoteIpAddress?.ToString(),
            cancellationToken);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await PopulateContactAsync(model, cancellationToken);
            ViewData["Title"] = "Contact";
            return View(model);
        }

        TempData["Success"] = "Thank you — your message has been sent. I will reply shortly.";
        return RedirectToAction(nameof(Contact));
    }

    [HttpGet("privacy")]
    public IActionResult Privacy()
    {
        ViewData["Title"] = "Privacy";
        return View();
    }

    private async Task PopulateContactAsync(ContactViewModel model, CancellationToken cancellationToken)
    {
        var settings = await _siteSettingService.GetDtoAsync(cancellationToken);

        model.Profile = await _portfolioService.GetProfileAsync(cancellationToken);
        model.SocialLinks = await _portfolioService.GetSocialLinksAsync(cancellationToken);
        model.ContactFormEnabled = settings.EnableContactForm;
    }
}
