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
        ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg"
    };

    private static readonly HashSet<string> DocumentExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx"
    };

    /// <summary>
    /// Leading bytes each format must start with. SVG is text, so it is checked
    /// separately; DOCX is a ZIP container and shares the PK signature.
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
        var isDocument = DocumentExtensions.Contains(extension);

        if (!isImage && !isDocument)
        {
            return FileSaveResult.Failure(
                $"'{extension}' files are not accepted. Allowed types: "
                + $"{string.Join(", ", ImageExtensions.Concat(DocumentExtensions))}.");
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

        await using (var stream = new FileStream(
            physicalPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        var webPath = $"/{UploadsRootSegment}/{folder}/{storedName}";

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

        return candidate.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            ? candidate
            : null;
    }

    private string WebRootPath =>
        _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

    private static async Task<bool> HasExpectedSignatureAsync(
        IFormFile file, string extension, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();

        if (extension == ".svg")
        {
            // SVG is XML; require a plausible root element within the opening bytes.
            var buffer = new byte[512];
            var read = await stream.ReadAsync(buffer, cancellationToken);
            var head = System.Text.Encoding.UTF8.GetString(buffer, 0, read);

            return head.Contains("<svg", StringComparison.OrdinalIgnoreCase)
                || head.Contains("<?xml", StringComparison.OrdinalIgnoreCase);
        }

        if (!Signatures.TryGetValue(extension, out var candidates))
        {
            return false;
        }

        var longest = candidates.Max(c => c.Length);
        var header = new byte[longest];
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, longest), cancellationToken);

        return candidates.Any(signature =>
            bytesRead >= signature.Length && header.Take(signature.Length).SequenceEqual(signature));
    }
}
