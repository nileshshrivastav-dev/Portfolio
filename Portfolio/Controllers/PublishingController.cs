using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Areas.Admin.Controllers;
using Portfolio.DTOs;
using Portfolio.Services;

namespace Portfolio.Controllers;

public sealed class Publication
{
    public Guid Id { get; set; }
    [Required] public string Kind { get; set; } = "Article";
    [Required, StringLength(120)] public string Title { get; set; } = "";
    [Required, StringLength(300)] public string Summary { get; set; } = "";
    [StringLength(30000)] public string? Body { get; set; }
    [StringLength(1024)] public string? Link { get; set; }
    public bool Published { get; set; }
    public DateTimeOffset Updated { get; set; }

    public static bool ValidLink(string kind, string? value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var u) || u.Scheme != "https"
            || !u.IsDefaultPort || u.UserInfo.Length != 0 || u.Segments.Length < 3) return false;
        return kind switch
        {
            "NuGet" => (u.Host is "nuget.org" or "www.nuget.org") && u.AbsolutePath.StartsWith("/packages/"),
            "LinkedIn" => (u.Host is "linkedin.com" or "www.linkedin.com") &&
                (u.AbsolutePath.StartsWith("/posts/") || u.AbsolutePath.StartsWith("/feed/update/urn:li:activity:")),
            _ => false
        };
    }
}

// Single-instance storage, like the dashboard counters. Never expose draft files in wwwroot.
internal sealed class PublicationStore(IWebHostEnvironment host)
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private readonly string file = Path.Combine(host.ContentRootPath, "App_Data", "publications.json");

    public async Task<List<Publication>> AccessAsync(Action<List<Publication>>? change = null)
    {
        await Gate.WaitAsync();
        try
        {
            var items = File.Exists(file)
                ? JsonSerializer.Deserialize<List<Publication>>(await File.ReadAllTextAsync(file))
                    ?? throw new InvalidDataException()
                : new List<Publication>();
            if (change != null)
            {
                change(items);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                await File.WriteAllTextAsync(file + ".tmp", JsonSerializer.Serialize(items));
                File.Move(file + ".tmp", file, true);
            }
            return items.OrderByDescending(x => x.Updated).ToList();
        }
        finally { Gate.Release(); }
    }
}

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class PublishingController(IWebHostEnvironment host) : AdminControllerBase
{
    private readonly PublicationStore store = new(host);

    [HttpGet]
    public async Task<IActionResult> Index(Guid? id)
    {
        var items = await store.AccessAsync();
        var item = id == null ? new Publication() : items.Find(x => x.Id == id);
        if (item == null) return NotFound();
        ViewData["Items"] = items;
        return View("~/Areas/Admin/Views/Publishing/Index.cshtml", item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Publication item)
    {
        if (item.Kind == "Article")
        {
            item.Link = null;
            if (item.Published && string.IsNullOrWhiteSpace(item.Body))
                ModelState.AddModelError(nameof(item.Body), "Add article text before publishing.");
        }
        else if (!Publication.ValidLink(item.Kind, item.Link))
            ModelState.AddModelError(nameof(item.Link), "Enter a valid HTTPS NuGet package or LinkedIn post URL.");
        if (!ModelState.IsValid)
        {
            ViewData["Items"] = await store.AccessAsync();
            return View("~/Areas/Admin/Views/Publishing/Index.cshtml", item);
        }

        bool saved = false;
        await store.AccessAsync(items =>
        {
            if (item.Id == Guid.Empty) item.Id = Guid.NewGuid();
            else if (items.RemoveAll(x => x.Id == item.Id) == 0) return;
            item.Updated = DateTimeOffset.UtcNow;
            items.Add(item);
            saved = true;
        });
        if (!saved) return NotFound();
        ShowSuccess(item.Published ? "Published." : "Saved as a private draft.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        await store.AccessAsync(items => items.RemoveAll(x => x.Id == id));
        ShowSuccess("Entry removed.");
        return RedirectToAction(nameof(Index));
    }
}

public sealed record InsightsPage(List<Publication> Items, IReadOnlyList<CertificationDto> Certificates,
    string? LinkedIn, Publication? Article);

public sealed class InsightsController(IWebHostEnvironment host, IPortfolioService portfolio) : Controller
{
    [HttpGet("/insights")]
    [HttpGet("/insights/{id:guid}")]
    public async Task<IActionResult> Index([FromRoute] Guid? id)
    {
        var items = (await new PublicationStore(host).AccessAsync()).Where(x => x.Published).ToList();
        var article = items.Find(x => x.Id == id && x.Kind == "Article");
        if (id != null && article == null) return NotFound();
        ViewData["Title"] = article?.Title ?? "Technical blog and developer resources";
        ViewData["MetaDescription"] = article?.Summary ?? "Technical articles, NuGet packages, certifications and LinkedIn updates.";
        ViewData["IsArticle"] = article != null;
        var social = (await portfolio.GetSocialLinksAsync()).FirstOrDefault(s =>
            Uri.TryCreate(s.Url, UriKind.Absolute, out var u) && u.Scheme == "https" &&
            (u.Host is "linkedin.com" or "www.linkedin.com"));
        return View(new InsightsPage(items, await portfolio.GetCertificationsAsync(), social?.Url, article));
    }
}
