namespace Portfolio.Helpers;

public static class Pagination
{
    public static int ClampPage(int pageNumber, int pageSize, int totalCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);
        ArgumentOutOfRangeException.ThrowIfNegative(totalCount);
        var lastPage = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        return Math.Clamp(pageNumber, 1, lastPage);
    }
}
