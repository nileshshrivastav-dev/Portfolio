namespace Portfolio.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    /// <summary>Shown in development only — it is a diagnostic aid, not user-facing content.</summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public int StatusCode { get; set; } = 500;

    public string Title { get; set; } = "Something went wrong";

    public string Message { get; set; } =
        "An unexpected error occurred while handling your request.";
}
