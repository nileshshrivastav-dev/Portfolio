using Portfolio.Helpers;
using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public interface IContactMessageRepository : IRepository<ContactMessage>
{
    /// <summary>Inbox listing with the admin's filter and search applied.</summary>
    Task<PagedResult<ContactMessage>> GetInboxAsync(
        string? searchTerm,
        bool? isRead,
        bool includeArchived,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ContactMessage>> GetRecentAsync(
        int count, CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts submissions from one IP since a cut-off. Used to rate-limit the public
    /// contact form.
    /// </summary>
    Task<int> CountFromAddressSinceAsync(
        string ipAddress, DateTime sinceUtc, CancellationToken cancellationToken = default);
}
