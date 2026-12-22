namespace Portfolio.Helpers;

/// <summary>
/// One page of results plus the counters the pager tag helper needs. Kept
/// dependency-free so it can travel from the repository all the way to a view model.
/// </summary>
public class PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> items, int totalCount, int pageNumber, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageSize = Math.Max(1, pageSize);
        PageNumber = Pagination.ClampPage(pageNumber, PageSize, totalCount);
    }

    public IReadOnlyList<T> Items { get; }

    public int TotalCount { get; }

    public int PageNumber { get; }

    public int PageSize { get; }

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>1-based index of the first item on this page, or 0 when empty.</summary>
    public int FirstItemOnPage => TotalCount == 0 ? 0 : ((PageNumber - 1) * PageSize) + 1;

    public int LastItemOnPage => (int)Math.Min((long)PageNumber * PageSize, TotalCount);

    public static PagedResult<T> Empty(int pageSize = 10) =>
        new(Array.Empty<T>(), 0, 1, pageSize);

    /// <summary>Projects the page onto a different item type, preserving the counters.</summary>
    public PagedResult<TOut> Map<TOut>(Func<T, TOut> selector) =>
        new(Items.Select(selector).ToList(), TotalCount, PageNumber, PageSize);
}
