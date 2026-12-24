using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using Portfolio.Controllers;
using Portfolio.Helpers;
using Portfolio.Helpers.Validation;

namespace Portfolio.Tests;

public class RegressionTests
{
    [TestCase(int.MaxValue, 10, 21, 3)]
    [TestCase(-10, 10, 21, 1)]
    [TestCase(500, 10, 0, 1)]
    [TestCase(2, 10, 21, 2)]
    public void PaginationClampsToAvailablePages(int requested, int size, int total, int actual)
    {
        Assert.That(Pagination.ClampPage(requested, size, total), Is.EqualTo(actual));
    }

    [Test]
    public void PaginationCountersDoNotOverflow()
    {
        var page = new PagedResult<int>(Array.Empty<int>(), int.MaxValue, int.MaxValue, 10);
        Assert.That(page.FirstItemOnPage, Is.EqualTo(2147483641));
        Assert.That(page.LastItemOnPage, Is.EqualTo(int.MaxValue));
    }

    [TestCase("https://example.org", true)]
    [TestCase("http://example.org", true)]
    [TestCase("mailto:owner@example.org", true)]
    [TestCase("javascript:alert(1)", false)]
    [TestCase("data:text/html,content", false)]
    [TestCase("//example.org", false)]
    [TestCase("mailto:", false)]
    public void SocialLinksAllowOnlySafeSchemes(string url, bool allowed)
    {
        Assert.That(SocialUrlAttribute.IsAllowed(url), Is.EqualTo(allowed));
    }

    [TestCase("/uploads/resumes/test.pdf", true)]
    [TestCase("/UPLOADS//RESUMES/test.docx", true)]
    [TestCase("/uploads/other/../resumes/test.png", true)]
    [TestCase("/uploads/resumes./test.pdf.", true)]
    [TestCase("/uploads/projects/test.png", false)]
    [TestCase("/images/avatar-placeholder.svg", false)]
    public void ResumeFilesAreExcludedFromStaticServing(string url, bool excluded)
    {
        Assert.That(UploadPathHelper.IsPrivateDocument(url), Is.EqualTo(excluded));
    }

    [TestCase(404, 404)]
    [TestCase(403, 403)]
    [TestCase(200, 404)]
    [TestCase(999, 404)]
    public void ErrorHandlerSetsActualResponseStatus(int requested, int expected)
    {
        var controller = new ErrorController(NullLogger<ErrorController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        Assert.That(controller.StatusCodeHandler(requested), Is.TypeOf<ViewResult>());
        Assert.That(controller.Response.StatusCode, Is.EqualTo(expected));
    }
}
