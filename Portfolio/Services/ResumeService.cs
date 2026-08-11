using Portfolio.Documents;
using Portfolio.DTOs;
using QuestPDF.Fluent;

namespace Portfolio.Services;

public interface IResumeService
{
    /// <summary>
    /// Renders the resume to PDF bytes from live database content, or returns null
    /// when there is no profile to render.
    /// </summary>
    Task<ResumeFile?> GenerateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The file the public Download button should serve: the uploaded resume when the
    /// owner has provided one, otherwise a freshly generated PDF.
    /// </summary>
    Task<ResumeFile?> GetDownloadAsync(CancellationToken cancellationToken = default);
}

/// <summary>A resume ready to be written to the response.</summary>
public record ResumeFile(byte[] Content, string FileName, string ContentType);

public class ResumeService : IResumeService
{
    private const string PdfContentType = "application/pdf";

    private readonly IPortfolioService _portfolioService;
    private readonly IFileService _fileService;
    private readonly ILogger<ResumeService> _logger;

    public ResumeService(
        IPortfolioService portfolioService, IFileService fileService, ILogger<ResumeService> logger)
    {
        _portfolioService = portfolioService;
        _fileService = fileService;
        _logger = logger;
    }

    public async Task<ResumeFile?> GenerateAsync(CancellationToken cancellationToken = default)
    {
        var model = await _portfolioService.GetResumeDataAsync(cancellationToken);
        if (model is null)
        {
            _logger.LogWarning("Resume requested but no profile exists.");
            return null;
        }

        var photo = await ReadPhotoAsync(model.Profile.ProfileImagePath, cancellationToken);

        // QuestPDF rendering is synchronous and CPU-bound; keep it off the request
        // thread so a burst of downloads cannot stall the server.
        var bytes = await Task.Run(
            () => new ResumeDocument(model, photo).GeneratePdf(), cancellationToken);

        _logger.LogInformation(
            "Generated resume PDF for {Name} ({Bytes} bytes).", model.Profile.FullName, bytes.Length);

        return new ResumeFile(bytes, model.FileName, PdfContentType);
    }

    public async Task<ResumeFile?> GetDownloadAsync(CancellationToken cancellationToken = default)
    {
        var profile = await _portfolioService.GetProfileAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(profile?.ResumeFilePath))
        {
            var physicalPath = _fileService.ResolvePhysicalPath(profile.ResumeFilePath);

            if (physicalPath is not null && File.Exists(physicalPath))
            {
                var bytes = await File.ReadAllBytesAsync(physicalPath, cancellationToken);
                var extension = Path.GetExtension(physicalPath);

                return new ResumeFile(
                    bytes,
                    $"{profile.FullName.Replace(' ', '_')}_Resume{extension}",
                    ContentTypeFor(extension));
            }

            // The path is set but the file is gone; fall through to generating one
            // rather than 404ing on a link the owner expects to work.
            _logger.LogWarning(
                "Uploaded resume {Path} is missing; falling back to the generated PDF.",
                profile.ResumeFilePath);
        }

        return await GenerateAsync(cancellationToken);
    }

    private async Task<byte[]?> ReadPhotoAsync(string? webPath, CancellationToken cancellationToken)
    {
        // SVG is not a raster format QuestPDF can place with Image().
        if (string.IsNullOrWhiteSpace(webPath)
            || webPath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var physicalPath = _fileService.ResolvePhysicalPath(webPath);
        if (physicalPath is null || !File.Exists(physicalPath))
        {
            return null;
        }

        try
        {
            return await File.ReadAllBytesAsync(physicalPath, cancellationToken);
        }
        catch (IOException ex)
        {
            // A missing photo should degrade the resume, not fail the download.
            _logger.LogWarning(ex, "Could not read profile photo {Path} for the resume.", physicalPath);
            return null;
        }
    }

    private static string ContentTypeFor(string extension) => extension.ToLowerInvariant() switch
    {
        ".pdf" => PdfContentType,
        ".doc" => "application/msword",
        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        _ => "application/octet-stream"
    };
}
