using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Portfolio;

public sealed class DailyTraffic
{
    public int Views { get; set; }
    public int Entries { get; set; }
    public int Mobile { get; set; }
    public int Downloads { get; set; }
    public Dictionary<string, int> Pages { get; set; } = new();
}

// Small single-instance IIS site. Keep only aggregated daily counts outside wwwroot.
public sealed class Traffic(IWebHostEnvironment host, ILogger<Traffic> log)
{
    private readonly string _file = Path.Combine(host.ContentRootPath, "App_Data", "traffic.json");
    private readonly SemaphoreSlim _gate = new(1, 1);
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddMinutes(330));

    private async Task<Dictionary<DateOnly, DailyTraffic>> LoadAsync()
    {
        if (!File.Exists(_file)) return new();
        return JsonSerializer.Deserialize<Dictionary<DateOnly, DailyTraffic>>(
            await File.ReadAllTextAsync(_file)) ?? new();
    }

    public async Task<Dictionary<DateOnly, DailyTraffic>?> ReadAsync()
    {
        await _gate.WaitAsync();
        try { return await LoadAsync(); }
        catch (Exception ex) { log.LogWarning(ex, "Cannot read traffic"); return null; }
        finally { _gate.Release(); }
    }

    public async Task CountAsync(string page, bool mobile, bool entry)
    {
        await _gate.WaitAsync();
        try
        {
            var today = Today;
            var data = await LoadAsync();
            foreach (var key in data.Keys.Where(k => k < today.AddDays(-89)).ToArray())
                data.Remove(key);
            if (!data.TryGetValue(today, out var row)) data[today] = row = new();
            if (page == "Download") row.Downloads++;
            else
            {
                row.Views++;
                if (entry) row.Entries++;
                if (mobile) row.Mobile++;
                row.Pages[page] = row.Pages.GetValueOrDefault(page) + 1;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
            await File.WriteAllTextAsync(_file + ".tmp", JsonSerializer.Serialize(data));
            File.Move(_file + ".tmp", _file, true);
        }
        catch (Exception ex) { log.LogWarning(ex, "Could not save traffic totals"); }
        finally { _gate.Release(); }
    }
}

public sealed class TrafficMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, Traffic traffic, VisitStore visits)
    {
        var request = context.Request;
        var action = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
        var page = (action?.ControllerName, action?.ActionName) switch
        {
            ("Home", "Index") => "Home",
            ("Home", "About" or "Skills" or "Experience" or "Contact" or "Privacy") => action!.ActionName,
            ("Projects", _) => "Projects",
            ("Resume", "Download") => "Download",
            _ => null
        };
        var agent = request.Headers.UserAgent.ToString();
        if (page != null && HttpMethods.IsGet(request.Method) && string.IsNullOrEmpty(request.RouteValues["area"]?.ToString())
            && context.User.Identity?.IsAuthenticated != true && !request.Headers.ContainsKey("Range")
            && !request.Headers["Sec-Purpose"].ToString().Contains("prefetch")
            && !new[] { "bot", "spider", "crawler" }.Any(s => agent.Contains(s, StringComparison.OrdinalIgnoreCase)))
        {
            if (request.Headers["DNT"] != "1" && request.Headers["Sec-GPC"] != "1")
                context.Response.Headers["Accept-CH"] = "Sec-CH-UA-Model";
            var entry = !Uri.TryCreate(request.Headers.Referer.ToString(), UriKind.Absolute, out var from)
                || !string.Equals(from.Host, request.Host.Host, StringComparison.OrdinalIgnoreCase);
            var mobile = agent.Contains("Mobile", StringComparison.OrdinalIgnoreCase) || agent.Contains("Android");
            context.Response.OnCompleted(async () =>
            {
                var response = context.Response;
                if (response.StatusCode != 200 || context.RequestAborted.IsCancellationRequested) return;
                if (page == "Download" ? response.Headers.ContentDisposition.ToString().StartsWith("attachment", StringComparison.OrdinalIgnoreCase)
                    : response.ContentType?.StartsWith("text/html") == true)
                {
                    await traffic.CountAsync(page, mobile, entry);
                    if (page != "Download") await visits.RecordAsync(context, page);
                }
            });
        }
        await next(context);
    }
}
