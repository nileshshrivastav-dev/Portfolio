using System.ComponentModel.DataAnnotations;

namespace Portfolio.Helpers.Validation;

/// <summary>
/// Rejects uploads above a byte ceiling. Applied to IFormFile properties on view
/// models so the check runs during model binding, before anything touches disk.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly long _maxBytes;

    public MaxFileSizeAttribute(long maxBytes) => _maxBytes = maxBytes;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IFormFile file || file.Length == 0)
        {
            return ValidationResult.Success;
        }

        if (file.Length > _maxBytes)
        {
            var limit = _maxBytes / 1024d / 1024d;
            return new ValidationResult(
                ErrorMessage ?? $"The file must be {limit:0.#} MB or smaller.",
                new[] { validationContext.MemberName ?? string.Empty });
        }

        return ValidationResult.Success;
    }
}

/// <summary>Restricts uploads to a whitelist of file extensions.</summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class AllowedExtensionsAttribute : ValidationAttribute
{
    private readonly string[] _extensions;

    public AllowedExtensionsAttribute(params string[] extensions) =>
        _extensions = extensions.Select(e => e.ToLowerInvariant()).ToArray();

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IFormFile file || file.Length == 0)
        {
            return ValidationResult.Success;
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!_extensions.Contains(extension))
        {
            return new ValidationResult(
                ErrorMessage ?? $"Allowed file types: {string.Join(", ", _extensions)}.",
                new[] { validationContext.MemberName ?? string.Empty });
        }

        return ValidationResult.Success;
    }
}
