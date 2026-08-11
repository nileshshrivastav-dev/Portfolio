namespace Portfolio.Services;

/// <summary>Well-known upload folders. Callers pick from these, never from user input.</summary>
public static class UploadFolders
{
    public const string Profile = "profile";
    public const string Projects = "projects";
    public const string Companies = "companies";
    public const string Certifications = "certifications";
    public const string Resumes = "resumes";
}

public interface IFileService
{
    /// <summary>
    /// Validates and stores an upload under wwwroot/uploads/{folder}, returning the
    /// web path to persist (e.g. "/uploads/projects/a1b2….png"). The stored name is
    /// generated, never taken from the client.
    /// </summary>
    Task<FileSaveResult> SaveAsync(
        IFormFile file, string folder, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a previously saved upload. Ignores nulls, unknown paths and anything
    /// outside the uploads root. Safe to call when replacing an image.
    /// </summary>
    void Delete(string? webPath);

    /// <summary>Absolute path for a stored web path, or null when it does not resolve.</summary>
    string? ResolvePhysicalPath(string? webPath);
}

/// <summary>Outcome of a save attempt — success carries the web path, failure the reason.</summary>
public record FileSaveResult(bool Succeeded, string? WebPath, string? Error)
{
    public static FileSaveResult Success(string webPath) => new(true, webPath, null);

    public static FileSaveResult Failure(string error) => new(false, null, error);
}
