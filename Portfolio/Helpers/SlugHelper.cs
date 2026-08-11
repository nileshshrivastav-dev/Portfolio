using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Portfolio.Helpers;

/// <summary>Turns project titles into URL-safe slugs.</summary>
public static partial class SlugHelper
{
    [GeneratedRegex(@"[^a-z0-9\s-]")]
    private static partial Regex InvalidCharacters();

    [GeneratedRegex(@"[\s-]+")]
    private static partial Regex Separators();

    public static string Generate(string input, int maxLength = 180)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        // Strip accents by decomposing to combining marks and dropping them.
        var normalized = input.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(ch);
            }
        }

        var slug = builder.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        slug = InvalidCharacters().Replace(slug, string.Empty);
        slug = Separators().Replace(slug, "-").Trim('-');

        return slug.Length <= maxLength ? slug : slug[..maxLength].Trim('-');
    }

    /// <summary>
    /// Appends -2, -3, … until the slug is free. <paramref name="exists"/> is supplied by
    /// the caller so this stays free of any data-access dependency.
    /// </summary>
    public static async Task<string> GenerateUniqueAsync(
        string input, Func<string, Task<bool>> exists, int maxLength = 180)
    {
        var baseSlug = Generate(input, maxLength);
        if (string.IsNullOrEmpty(baseSlug))
        {
            baseSlug = "item";
        }

        var candidate = baseSlug;
        var suffix = 2;

        while (await exists(candidate))
        {
            var suffixText = $"-{suffix++}";
            var trimTo = Math.Min(baseSlug.Length, maxLength - suffixText.Length);
            candidate = string.Concat(baseSlug.AsSpan(0, trimTo).ToString().Trim('-'), suffixText);
        }

        return candidate;
    }
}
