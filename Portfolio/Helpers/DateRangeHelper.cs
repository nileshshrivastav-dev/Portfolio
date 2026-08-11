using System.Globalization;

namespace Portfolio.Helpers;

/// <summary>
/// Formats the "Jan 2024 — Present · 1 yr 7 mos" strings used on the experience
/// timeline and in the generated resume. One implementation, two consumers.
/// </summary>
public static class DateRangeHelper
{
    private const string PresentLabel = "Present";

    public static string Format(DateOnly start, DateOnly? end, bool isCurrent = false)
    {
        var endLabel = isCurrent || end is null
            ? PresentLabel
            : ToMonthYear(end.Value);

        return $"{ToMonthYear(start)} — {endLabel}";
    }

    public static string ToMonthYear(DateOnly date) =>
        date.ToString("MMM yyyy", CultureInfo.InvariantCulture);

    /// <summary>
    /// Inclusive duration in whole months, rendered as "2 yrs 3 mos". An open-ended
    /// range is measured against today.
    /// </summary>
    public static string Duration(DateOnly start, DateOnly? end, bool isCurrent = false)
    {
        var finish = isCurrent || end is null
            ? DateOnly.FromDateTime(DateTime.UtcNow)
            : end.Value;

        if (finish < start)
        {
            return string.Empty;
        }

        var months = ((finish.Year - start.Year) * 12) + finish.Month - start.Month + 1;
        var years = months / 12;
        var remainingMonths = months % 12;

        var parts = new List<string>(2);
        if (years > 0)
        {
            parts.Add($"{years} {(years == 1 ? "yr" : "yrs")}");
        }

        if (remainingMonths > 0 || years == 0)
        {
            parts.Add($"{remainingMonths} {(remainingMonths == 1 ? "mo" : "mos")}");
        }

        return string.Join(' ', parts);
    }

    /// <summary>Splits a stored comma-separated list into trimmed, non-empty values.</summary>
    public static IReadOnlyList<string> SplitCsv(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? Array.Empty<string>()
            : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Splits a stored multi-line description into trimmed bullet points.</summary>
    public static IReadOnlyList<string> SplitLines(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? Array.Empty<string>()
            : value.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
