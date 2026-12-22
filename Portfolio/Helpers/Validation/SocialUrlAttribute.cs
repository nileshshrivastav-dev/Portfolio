using System.ComponentModel.DataAnnotations;

namespace Portfolio.Helpers.Validation;

public sealed class SocialUrlAttribute : ValidationAttribute
{
    public SocialUrlAttribute() : base("Enter an absolute HTTP, HTTPS or mailto URL.") { }

    public override bool IsValid(object? value) => value is null ||
        value is string url && (string.IsNullOrWhiteSpace(url) || IsAllowed(url));

    public static bool IsAllowed(string? value) =>
        Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var url) &&
        (((url.Scheme is "http" or "https") && !string.IsNullOrEmpty(url.Host)) ||
         (url.Scheme == "mailto" && url.OriginalString.Length > "mailto:".Length));
}
