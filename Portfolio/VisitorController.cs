using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Helpers;

namespace Portfolio;

public sealed record VisitDetails(Guid Id, DateTimeOffset At, string Ip, string Device,
    string? Model, string? Name, string? City, decimal? Latitude, decimal? Longitude);

public sealed class VisitInput
{
    public bool Consent { get; set; }
    [MaxLength(60)] public string? Name { get; set; }
    [MaxLength(80)] public string? City { get; set; }
    [MaxLength(64)] public string? Model { get; set; }
    [Range(-90, 90)] public decimal? Latitude { get; set; }
    [Range(-180, 180)] public decimal? Longitude { get; set; }
}

// Store separately from the anonymous counters. Single IIS instance, outside wwwroot.
public sealed class VisitStore(IWebHostEnvironment host)
{
    private readonly string _file = Path.Combine(host.ContentRootPath, "App_Data", "shared-visits.json");
    private readonly SemaphoreSlim _gate = new(1, 1);

    public static List<VisitDetails> Retained(IEnumerable<VisitDetails> rows, DateTimeOffset now) =>
        rows.Where(r => r.At > now.AddDays(-7)).OrderByDescending(r => r.At).Take(200).ToList();

    public async Task<(List<VisitDetails> Rows, bool Limited)> AccessAsync(VisitDetails? add = null, Guid? remove = null)
    {
        await _gate.WaitAsync();
        try
        {
            var saved = File.Exists(_file)
                ? JsonSerializer.Deserialize<List<VisitDetails>>(await File.ReadAllTextAsync(_file))
                    ?? throw new InvalidDataException()
                : new List<VisitDetails>();
            var now = DateTimeOffset.UtcNow;
            var rows = Retained(saved, now);
            if (remove.HasValue) rows.RemoveAll(r => r.Id == remove.Value);
            if (add != null)
            {
                if (rows.Any(r => r.Ip == add.Ip && r.At > now.AddMinutes(-1)))
                    return (rows, true);
                rows.Insert(0, add);
                if (rows.Count > 200) rows.RemoveAt(200);
            }
            if (add != null || saved.Count != rows.Count)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
                await File.WriteAllTextAsync(_file + ".tmp", JsonSerializer.Serialize(rows));
                File.Move(_file + ".tmp", _file, true);
            }
            return (rows, false);
        }
        finally { _gate.Release(); }
    }
}

[Route("visit-details")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class VisitorController(VisitStore store, ILogger<VisitorController> logger) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(8192)]
    public async Task<IActionResult> Share([FromForm] VisitInput input)
    {
        if (!input.Consent || !ModelState.IsValid || input.Latitude.HasValue != input.Longitude.HasValue)
            return BadRequest();
        if (User.Identity?.IsAuthenticated == true) return Forbid();
        var address = HttpContext.Connection.RemoteIpAddress;
        if (address == null) return StatusCode(503);
        if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
        var row = new VisitDetails(Guid.NewGuid(), DateTimeOffset.UtcNow, address.ToString(),
            Device(Request.Headers.UserAgent.ToString()), input.Model?.Trim(), input.Name?.Trim(),
            input.City?.Trim(), Round(input.Latitude), Round(input.Longitude));
        try
        {
            var result = await store.AccessAsync(add: row);
            return result.Limited ? StatusCode(429) : NoContent();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Visit storage unavailable");
            return StatusCode(503);
        }
    }

    [HttpPost("remove/{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(Guid id)
    {
        await store.AccessAsync(remove: id);
        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    [NonAction]
    public static decimal? Round(decimal? value) => value.HasValue ? Math.Round(value.Value, 1) : null;

    [NonAction]
    public static string Device(string agent)
    {
        bool Has(string text) => agent.Contains(text, StringComparison.OrdinalIgnoreCase);
        if (Has("iPhone")) return "iPhone · iOS";
        if (Has("iPad")) return "iPad · iPadOS";
        if (Has("Android")) return Has("Mobile") ? "Phone · Android" : "Tablet · Android";
        if (Has("Windows")) return "PC · Windows";
        if (Has("CrOS")) return "PC · ChromeOS";
        if (Has("Macintosh")) return "Mac · macOS";
        if (Has("Linux")) return "PC · Linux";
        return "Unknown device";
    }
}
