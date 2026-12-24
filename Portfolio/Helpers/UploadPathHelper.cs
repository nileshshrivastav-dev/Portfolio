namespace Portfolio.Helpers;

public static class UploadPathHelper
{
    public static bool IsPrivateDocument(string? requestPath)
    {
        // Normalize separators and dot segments before examining the path. All
        // document types served by the application belong to the resume endpoint.
        if (string.IsNullOrEmpty(requestPath))
        {
            return false;
        }

        var parts = new List<string>();
        foreach (var part in requestPath.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".") continue;
            if (part == "..")
            {
                if (parts.Count > 0) parts.RemoveAt(parts.Count - 1);
                continue;
            }
            // Windows may ignore trailing dots/spaces when resolving a path.
            parts.Add(part.TrimEnd(' ', '.'));
        }

        return (parts.Count >= 2 && parts[0].Equals("uploads", StringComparison.OrdinalIgnoreCase)
                && parts[1].Equals("resumes", StringComparison.OrdinalIgnoreCase))
            || Path.GetExtension(requestPath.TrimEnd(' ', '.')).ToLowerInvariant() is ".pdf" or ".doc" or ".docx";
    }
}
