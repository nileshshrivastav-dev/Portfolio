namespace Portfolio.Helpers;

/// <summary>
/// Non-generic view of a <see cref="PagedResult{T}"/> plus the route information the
/// _Pager partial needs. Non-generic so one partial serves every paged table.
/// </summary>
public class PagerModel
{
    public int PageNumber { get; init; } = 1;

    public int TotalPages { get; init; }

    public int TotalCount { get; init; }

    public int FirstItemOnPage { get; init; }

    public int LastItemOnPage { get; init; }

    public string Action { get; init; } = "Index";

    public string? Controller { get; init; }

    public string? Area { get; init; }

    /// <summary>
    /// Filters to carry across page links (search terms and the like). The page
    /// number is added by the partial.
    /// </summary>
    public IDictionary<string, string?> RouteValues { get; init; } =
        new Dictionary<string, string?>();

    public string ItemNoun { get; init; } = "items";

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;

    public static PagerModel From<T>(
        PagedResult<T> page,
        string action,
        string? controller = null,
        string? area = null,
        IDictionary<string, string?>? routeValues = null,
        string itemNoun = "items") => new()
        {
            PageNumber = page.PageNumber,
            TotalPages = page.TotalPages,
            TotalCount = page.TotalCount,
            FirstItemOnPage = page.FirstItemOnPage,
            LastItemOnPage = page.LastItemOnPage,
            Action = action,
            Controller = controller,
            Area = area,
            RouteValues = routeValues ?? new Dictionary<string, string?>(),
            ItemNoun = itemNoun
        };

    /// <summary>
    /// Window of page numbers to render, capped so a long list does not produce a
    /// hundred links.
    /// </summary>
    public IEnumerable<int> VisiblePages(int window = 2)
    {
        var start = Math.Max(1, PageNumber - window);
        var end = (int)Math.Min(TotalPages, (long)PageNumber + window);

        for (var i = start; i <= end; i++)
        {
            yield return i;
            if (i == end)
            {
                yield break;
            }
        }
    }
}
