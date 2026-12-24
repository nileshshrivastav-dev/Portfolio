using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Helpers;
using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public class ContactMessageRepository : Repository<ContactMessage>, IContactMessageRepository
{
    public ContactMessageRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<ContactMessage>> GetInboxAsync(
        string? searchTerm,
        bool? isRead,
        bool includeArchived,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = DbSet.AsNoTracking().AsQueryable();

        if (!includeArchived)
        {
            query = query.Where(m => !m.IsArchived);
        }

        if (isRead.HasValue)
        {
            query = query.Where(m => m.IsRead == isRead.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(m =>
                m.Name.Contains(term) ||
                m.Email.Contains(term) ||
                (m.Subject != null && m.Subject.Contains(term)) ||
                m.Message.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        pageNumber = Pagination.ClampPage(pageNumber, pageSize, totalCount);

        var items = await query
            .OrderByDescending(m => m.CreatedAtUtc)
            .ThenByDescending(m => m.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ContactMessage>(items, totalCount, pageNumber, pageSize);
    }

    public Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking().CountAsync(m => !m.IsRead && !m.IsArchived, cancellationToken);

    public async Task<IReadOnlyList<ContactMessage>> GetRecentAsync(
        int count, CancellationToken cancellationToken = default) =>
        await DbSet.AsNoTracking()
                   .Where(m => !m.IsArchived)
                   .OrderByDescending(m => m.CreatedAtUtc)
                   .Take(count)
                   .ToListAsync(cancellationToken);

    public Task<int> CountFromAddressSinceAsync(
        string ipAddress, DateTime sinceUtc, CancellationToken cancellationToken = default) =>
        DbSet.AsNoTracking()
             .CountAsync(m => m.IpAddress == ipAddress && m.CreatedAtUtc >= sinceUtc, cancellationToken);
}
