using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Models;

namespace Portfolio.Controllers;

/// <summary>
/// Handles both branches of the error pipeline: UseStatusCodePagesWithReExecute
/// sends status-only responses to /error/{code}, and UseExceptionHandler sends
/// unhandled exceptions to /error.
/// </summary>
[Route("error")]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
// The global AutoValidateAntiforgeryToken filter would reject the re-executed request
// whenever the failing one was a POST, replacing the error page with an empty 400.
// Opting out is safe here because these actions only render a static page.
[IgnoreAntiforgeryToken]
public class ErrorController : Controller
{
    private readonly ILogger<ErrorController> _logger;

    public ErrorController(ILogger<ErrorController> logger) => _logger = logger;

    // Routed for every verb rather than GET alone: the error pipeline re-executes
    // using the original request's method, so a failed POST would otherwise be
    // answered with 405 instead of the page for the status it actually produced.
    [Route("")]
    public IActionResult Index()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        if (feature is not null)
        {
            _logger.LogError(
                feature.Error,
                "Unhandled exception while processing {Path}.",
                feature.Path);
        }

        Response.StatusCode = StatusCodes.Status500InternalServerError;

        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = StatusCodes.Status500InternalServerError,
            Title = "Something went wrong",
            Message = "An unexpected error occurred. The problem has been logged and will be looked at."
        });
    }

    [Route("{statusCode:int}")]
    public IActionResult StatusCodeHandler(int statusCode)
    {
        if (statusCode is < 400 or > 599)
        {
            statusCode = StatusCodes.Status404NotFound;
        }

        Response.StatusCode = statusCode;

        var reExecute = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

        if (statusCode == StatusCodes.Status404NotFound && reExecute is not null)
        {
            _logger.LogInformation(
                "404 for {OriginalPath}{OriginalQuery}.",
                reExecute.OriginalPath, reExecute.OriginalQueryString);
        }

        var (title, message) = statusCode switch
        {
            StatusCodes.Status404NotFound =>
                ("Page not found", "The page you are looking for does not exist or has been moved."),
            StatusCodes.Status403Forbidden =>
                ("Access denied", "You do not have permission to view this page."),
            StatusCodes.Status400BadRequest =>
                ("Bad request", "The request could not be understood."),
            _ =>
                ("Something went wrong", "An unexpected error occurred while handling your request.")
        };

        return View("Index", new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = statusCode,
            Title = title,
            Message = message
        });
    }
}
