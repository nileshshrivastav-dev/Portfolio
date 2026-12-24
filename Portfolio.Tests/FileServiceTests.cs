using System.IO.Compression;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using Portfolio.Services;

namespace Portfolio.Tests;

public class FileServiceTests
{
    private string _directory = null!;
    private FileService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
        _service = new FileService(new TestWebEnvironment { WebRootPath = _directory },
            NullLogger<FileService>.Instance);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_directory, recursive: true);

    [TestCase("file.svg", "<svg><script>test</script></svg>", UploadFolders.Companies)]
    [TestCase("file.webp", "RIFF1234WAVE", UploadFolders.Projects)]
    [TestCase("file.png", "%PDF-1.7", UploadFolders.Projects)]
    [TestCase("file.pdf", "%PDF-1.7", UploadFolders.Projects)]
    public async Task RejectsUnexpectedUpload(string name, string contents, string folder)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(contents));
        var file = new FormFile(stream, 0, stream.Length, "file", name);
        var result = await _service.SaveAsync(file, folder);
        Assert.That(result.Succeeded, Is.False);
        Assert.That(Directory.GetFiles(_directory, "*", SearchOption.AllDirectories), Is.Empty);
    }

    [Test]
    public async Task RejectsGenericZipRenamedDocx()
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            archive.CreateEntry("unrelated.txt");
        }
        stream.Position = 0;
        var result = await _service.SaveAsync(
            new FormFile(stream, 0, stream.Length, "file", "fake.docx"), UploadFolders.Resumes);
        Assert.That(result.Succeeded, Is.False);
    }

    [Test]
    public async Task StoresValidPngInImageFolder()
    {
        // Tiny, valid PNG image.
        var bytes = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+a7V0AAAAASUVORK5CYII=");
        using var stream = new MemoryStream(bytes);
        var result = await _service.SaveAsync(
            new FormFile(stream, 0, stream.Length, "file", "image.png"), UploadFolders.Profile);
        Assert.That(result.Succeeded, Is.True);
        Assert.That(File.Exists(_service.ResolvePhysicalPath(result.WebPath)), Is.True);
    }

    [Test]
    public void DoesNotResolvePathOutsideUploads() =>
        Assert.That(_service.ResolvePhysicalPath("/uploads/../appsettings.json"), Is.Null);

    private sealed class TestWebEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "Portfolio.Tests";
        public string EnvironmentName { get; set; } = "Testing";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = string.Empty;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}
