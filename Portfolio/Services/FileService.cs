namespace Portfolio.Services;

/// <summary>
/// Stores uploads on the local file system under wwwroot/uploads.
///
/// Three rules keep this safe: the target folder comes from <see cref="UploadFolders"/>
/// and never from the request, the stored file name is generated rather than taken
/// from the client, and the file's leading bytes must match its claimed extension so
/// a renamed executable cannot land in a web-served directory.
/// </summary>
public class FileService : IFileService
{
    private const string UploadsRootSegment = "uploads";
    private const long MaxImageBytes = 3 * 1024 * 1024;   // 3 MB
    private const long MaxDocumentBytes = 8 * 1024 * 1024; // 8 MB

    private static readonly HashSet<string> AllowedFolders = new(StringComparer.OrdinalIgnoreCase)
    {
        UploadFolders.Profile,
        UploadFolders.Projects,
        UploadFolders.Companies,
        UploadFolders.Certifications,
        UploadFolders.Resumes
    };

    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp"
    };

    private static readonly HashSet<string> DocumentExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx"
    };

    /// <summary>
    /// Leading bytes each format must start with. WEBP and DOCX require additional checks.
    /// </summary>
    private static readonly Dictionary<string, byte[][]> Signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".jpeg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".png"] = new[] { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } },
        [".gif"] = new[] { "GIF87a"u8.ToArray(), "GIF89a"u8.ToArray() },
        [".webp"] = new[] { "RIFF"u8.ToArray() },
        [".pdf"] = new[] { "%PDF"u8.ToArray() },
        [".docx"] = new[] { new byte[] { 0x50, 0x4B, 0x03, 0x04 } },
        [".doc"] = new[] { new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 } }
    };

    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<FileService> _logger;

    public FileService(IWebHostEnvironment environment, ILogger<FileService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<FileSaveResult> SaveAsync(
        IFormFile file, string folder, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            return FileSaveResult.Failure("No file was supplied.");
        }

        if (!AllowedFolders.Contains(folder))
        {
            // A caller bug, not a user error — fail loudly rather than writing somewhere odd.
            throw new ArgumentException($"'{folder}' is not a known upload folder.", nameof(folder));
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var isImage = ImageExtensions.Contains(extension);

        var isResume = folder.Equals(UploadFolders.Resumes, StringComparison.OrdinalIgnoreCase);
        var allowedExtensions = isResume ? DocumentExtensions : ImageExtensions;
        if (!allowedExtensions.Contains(extension))
        {
            return FileSaveResult.Failure(
                $"'{extension}' files are not accepted. Allowed types: {string.Join(", ", allowedExtensions)}.");
        }

        var maxBytes = isImage ? MaxImageBytes : MaxDocumentBytes;
        if (file.Length > maxBytes)
        {
            return FileSaveResult.Failure(
                $"The file must be {maxBytes / 1024 / 1024} MB or smaller.");
        }

        if (!await HasExpectedSignatureAsync(file, extension, cancellationToken))
        {
            return FileSaveResult.Failure(
                "The file contents do not match its extension. Please upload a genuine "
                + $"{extension.TrimStart('.').ToUpperInvariant()} file.");
        }

        var uploadsRoot = Path.Combine(WebRootPath, UploadsRootSegment, folder);
        Directory.CreateDirectory(uploadsRoot);

        var storedName = $"{Guid.NewGuid():N}{extension}";
        var physicalPath = Path.Combine(uploadsRoot, storedName);

        var webPath = $"/{UploadsRootSegment}/{folder}/{storedName}";
        var created = false;
        try
        {
            await using var stream = new FileStream(
                physicalPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            created = true;
            await file.CopyToAsync(stream, cancellationToken);
        }
        catch
        {
            if (created)
            {
                Delete(webPath);
            }
            throw;
        }

        _logger.LogInformation(
            "Stored upload {WebPath} ({Bytes} bytes, original name {OriginalName}).",
            webPath, file.Length, file.FileName);

        return FileSaveResult.Success(webPath);
    }

    public void Delete(string? webPath)
    {
        var physicalPath = ResolvePhysicalPath(webPath);
        if (physicalPath is null || !File.Exists(physicalPath))
        {
            return;
        }

        try
        {
            File.Delete(physicalPath);
            _logger.LogInformation("Deleted upload {WebPath}.", webPath);
        }
        catch (IOException ex)
        {
            // A locked or already-removed file must not fail the surrounding edit.
            _logger.LogWarning(ex, "Could not delete upload {WebPath}.", webPath);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Not permitted to delete upload {WebPath}.", webPath);
        }
    }

    public string? ResolvePhysicalPath(string? webPath)
    {
        if (string.IsNullOrWhiteSpace(webPath))
        {
            return null;
        }

        var relative = webPath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
        var candidate = Path.GetFullPath(Path.Combine(WebRootPath, relative));

        // Contain the result inside the uploads root, so a stored value like
        // "../../appsettings.json" cannot escape.
        var uploadsRoot = Path.GetFullPath(Path.Combine(WebRootPath, UploadsRootSegment));

        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        return candidate.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, comparison)
            ? candidate
            : null;
    }

    private string WebRootPath =>
        _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

    private static async Task<bool> HasExpectedSignatureAsync(
        IFormFile file, string extension, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();

        if (!Signatures.TryGetValue(extension, out var candidates))
        {
            return false;
        }

        var longest = extension == ".webp" ? 12 : candidates.Max(c => c.Length);
        var header = new byte[longest];
        var bytesRead = await stream.ReadAtLeastAsync(header, longest, false, cancellationToken);

        if (!candidates.Any(signature =>
            bytesRead >= signature.Length && header.AsSpan(0, signature.Length).SequenceEqual(signature)))
        {
            return false;
        }

        if (extension == ".webp")
        {
            return bytesRead >= 12 && header.AsSpan(8, 4).SequenceEqual("WEBP"u8);
        }

        if (extension == ".docx")
        {
            // A generic ZIP must not be accepted as a Word document.
            try
            {
                await using var docxStream = file.OpenReadStream();
                using var archive = new System.IO.Compression.ZipArchive(docxStream,
                    System.IO.Compression.ZipArchiveMode.Read);
                return archive.GetEntry("[Content_Types].xml") is not null
                    && archive.GetEntry("word/document.xml") is not null;
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        return true;
    }
}
