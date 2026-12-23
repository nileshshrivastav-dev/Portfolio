using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Portfolio.Services;

namespace Portfolio;

[Route("api/portfolio")]
public sealed class PublicDataController(IPortfolioService portfolio, IMemoryCache cache,
    IHttpClientFactory clients, ILogger<PublicDataController> logger) : ControllerBase
{
    [HttpGet("facts")]
    public async Task<IActionResult> Facts(CancellationToken token)
    {
        if (cache.TryGetValue("chat-facts", out object? facts)) return Ok(facts);
        var data = await portfolio.GetResumeDataAsync(token);
        if (data == null) return NotFound();
        var p = data.Profile;
        // Explicit public projection. No customer messages, personal contact fields or upload paths.
        facts = new
        {
            p.FullName, p.Title, p.ShortIntro, p.AvailableForHire, p.YearsOfExperience,
            Skills = data.SkillCategories.SelectMany(c => c.Skills).Select(s => s.Name),
            Projects = data.Projects.Select(x => new { x.Title, x.ShortDescription, x.Technologies }),
            Roles = data.Experiences.Select(x => new { x.JobTitle, x.CompanyName, x.DateRange }),
            Education = data.Educations.Select(x => new { x.Degree, x.Institution })
        };
        cache.Set("chat-facts", facts, TimeSpan.FromMinutes(5));
        return Ok(facts);
    }

    private static readonly SemaphoreSlim CalendarLock = new(1, 1);

    [HttpGet("festivals")]
    public async Task<IActionResult> Festivals(CancellationToken token)
    {
        await CalendarLock.WaitAsync(token);
        try
        {
            if (cache.TryGetValue("india-days", out object? saved)) return Ok(saved);
            using var client = clients.CreateClient("festivals");
            client.MaxResponseContentBufferSize = 2_000_000;
            const string feed = "https://calendar.google.com/calendar/ical/en.indian%23holiday%40group.v.calendar.google.com/public/basic.ics";
            var events = ParseCalendar(await client.GetStringAsync(feed, token));
            if (events.Count == 0) throw new InvalidDataException("Empty holiday calendar");
            cache.Set("india-days", events, TimeSpan.FromHours(12));
            cache.Set("last-india-days", events, TimeSpan.FromDays(14));
            return Ok(events);
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Holiday feed unavailable");
            var fallback = cache.Get<List<Holiday>>("last-india-days") ?? new();
            cache.Set("india-days", fallback, TimeSpan.FromMinutes(30));
            return Ok(fallback);
        }
        finally { CalendarLock.Release(); }
    }

    public record Holiday(DateOnly Date, string Name);

    [NonAction]
    public static List<Holiday> ParseCalendar(string source)
    {
        var rows = new List<Holiday>();
        foreach (var block in source.Replace("\r", "").Replace("\n ", "").Split("BEGIN:VEVENT").Skip(1))
        {
            var lines = block.Split('\n');
            var date = lines.FirstOrDefault(l => l.StartsWith("DTSTART;VALUE=DATE:") || l.StartsWith("DTSTART:"));
            var name = lines.FirstOrDefault(l => l.StartsWith("SUMMARY:"))?[8..].Trim();
            if (name is { Length: > 0 and < 100 } && DateOnly.TryParseExact(date?.Split(':').Last(),
                "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
                rows.Add(new(day, name));
        }
        return rows;
    }
}
