using System.Net;
using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Helpers;

namespace Portfolio;

public sealed record VisitDetails(Guid Id, DateTimeOffset At, string Ip, string Device,
    string? Model, string? Page = null, string? Browser = null);

public static class CountryIndex
{
    // Sorted records: one family byte, two 16-byte network-order bounds, two ASCII letters.
    public static string? Lookup(Stream index, IPAddress ip) => Find(index, ip, false);
    public static string? CityKey(Stream index, IPAddress ip) => Find(index, ip, true);

    private static string? Find(Stream index, IPAddress ip, bool city)
    {
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        var bytes = ip.GetAddressBytes();
        Span<byte> key = stackalloc byte[16];
        key.Clear();
        bytes.AsSpan().CopyTo(key[(16 - bytes.Length)..]);
        Span<byte> row = stackalloc byte[city ? 37 : 35];
        long low = 0, high = index.Length / row.Length - 1;
        while (low <= high)
        {
            long mid = low + (high - low) / 2;
            index.Position = mid * row.Length;
            index.ReadExactly(row);
            int family = bytes.Length == 4 ? 4 : 6;
            if (family < row[0] || (family == row[0] && key.SequenceCompareTo(row[1..17]) < 0))
                high = mid - 1;
            else if (family > row[0] || key.SequenceCompareTo(row[17..33]) > 0)
                low = mid + 1;
            else return city
                ? System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(row[33..]).ToString(CultureInfo.InvariantCulture)
                : System.Text.Encoding.ASCII.GetString(row[33..]);
        }
        return null;
    }
}

// Store separately from the anonymous counters. Single IIS instance, outside wwwroot.
public sealed class VisitStore(IWebHostEnvironment host, ILogger<VisitStore> logger)
{
    private readonly string _file = Path.Combine(host.ContentRootPath, "App_Data", "shared-visits.json");
    private readonly SemaphoreSlim _gate = new(1, 1);

    private readonly Lazy<string[]> _cities = new(() =>
        File.ReadAllLines(Path.Combine(host.ContentRootPath, "App_Data", "cities.txt")));

    public string NetworkCity(string address)
    {
        try
        {
            if (!IPAddress.TryParse(address, out var ip)) return "Unknown";
            using var file = File.OpenRead(Path.Combine(host.ContentRootPath, "App_Data", "cities.bin"));
            return int.TryParse(CountryIndex.CityKey(file, ip), out var key) && (uint)key < _cities.Value.Length
                ? _cities.Value[key] : "Unknown";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return "Unknown"; }
    }

    public static string BrowserName(string agent)
    {
        bool Has(string token) => agent.Contains(token, StringComparison.OrdinalIgnoreCase);
        if (Has("Edg/") || Has("EdgiOS/") || Has("EdgA/")) return "Edge";
        if (Has("OPR/") || Has("OPiOS/")) return "Opera";
        if (Has("SamsungBrowser/")) return "Samsung Internet";
        if (Has("Firefox/") || Has("FxiOS/")) return "Firefox";
        if (Has("Chrome/") || Has("CriOS/")) return "Chrome";
        return Has("Safari/") ? "Safari" : "Unknown";
    }

    public static (int Active, int Seen, int Returning) Audience(IEnumerable<VisitDetails> rows, DateTimeOffset now)
    {
        var groups = rows.GroupBy(r => (r.Ip, r.Device)).ToList();
        return (groups.Count(g => g.Any(r => r.At > now.AddMinutes(-5))), groups.Count,
            groups.Count(g =>
            {
                var times = g.Select(r => r.At).OrderBy(t => t).ToArray();
                return times.Zip(times.Skip(1), (a, b) => b - a).Any(gap => gap >= TimeSpan.FromMinutes(30));
            }));
    }

    public string NetworkCountry(string address)
    {
        try
        {
            var path = Path.Combine(host.ContentRootPath, "App_Data", "country.bin");
            if (!IPAddress.TryParse(address, out var ip) || !File.Exists(path)) return "Unknown";
            using var file = File.OpenRead(path);
            var code = CountryIndex.Lookup(file, ip);
            return code == null || code == "ZZ" ? "Unknown" : new RegionInfo(code).EnglishName;
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException)
        {
            return "Unknown";
        }
    }

    public async Task RecordAsync(HttpContext context, string page)
    {
        var request = context.Request;
        var address = context.Connection.RemoteIpAddress;
        if (address == null || request.Headers["DNT"] == "1" || request.Headers["Sec-GPC"] == "1") return;
        if (address.IsIPv4MappedToIPv6) address = address.MapToIPv4();
        var agent = request.Headers.UserAgent.ToString();
        var model = request.Headers["Sec-CH-UA-Model"].ToString().Trim(' ', '"');
        if (model.Length == 0 && agent.Contains("Android") && agent.Contains(" Build/"))
        {
            var prefix = agent.Split(" Build/", 2)[0];
            var start = prefix.LastIndexOf(';');
            if (start >= 0) model = prefix[(start + 1)..].Trim();
        }
        var row = new VisitDetails(Guid.NewGuid(), DateTimeOffset.UtcNow, address.ToString(),
            VisitorController.Device(agent), model.Length is > 0 and <= 64 && model != "K" ? model : null, page, BrowserName(agent));
        try { await AccessAsync(add: row); }
        catch (Exception ex) { logger.LogWarning(ex, "Unable to record visit details"); }
    }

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
                if (rows.Any(r => r.Ip == add.Ip && r.Device == add.Device && r.Page == add.Page && r.At > now.AddMinutes(-1)))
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
public sealed class VisitorController(VisitStore store) : Controller
{
    [HttpPost("remove/{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(Guid id, [FromForm] int visitPage = 1, [FromForm] int days = 30)
    {
        await store.AccessAsync(remove: id);
        return RedirectToAction("Index", "Dashboard", new { area = "Admin", visitPage, days }, "recent-visits");
    }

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
