using Portfolio.DTOs;
using Portfolio.Helpers;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface IContactService
{
    /// <summary>
    /// Stores a contact-form submission. Returns a failure result when the sender has
    /// exceeded the per-address rate limit rather than throwing.
    /// </summary>
    Task<ContactSubmitResult> SubmitAsync(
        string name, string email, string? subject, string message, string? ipAddress,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ContactMessageDto>> GetInboxAsync(
        string? searchTerm, bool? isRead, bool includeArchived, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default);

    Task<ContactMessageDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Marks a message read on first open. No-op when it is already read.</summary>
    Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> SetArchivedAsync(int id, bool archived, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ContactMessageDto>> GetRecentAsync(
        int count, CancellationToken cancellationToken = default);
}

public record ContactSubmitResult(bool Succeeded, string? Error)
{
    public static ContactSubmitResult Success() => new(true, null);

    public static ContactSubmitResult Failure(string error) => new(false, error);
}

public class ContactService : IContactService
{
    /// <summary>Submissions allowed from one address inside <see cref="RateLimitWindow"/>.</summary>
    private const int RateLimitCount = 5;

    private static readonly TimeSpan RateLimitWindow = TimeSpan.FromHours(1);

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ContactService> _logger;

    public ContactService(IUnitOfWork unitOfWork, ILogger<ContactService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ContactSubmitResult> SubmitAsync(
        string name, string email, string? subject, string message, string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(ipAddress))
        {
            var recentCount = await _unitOfWork.ContactMessages.CountFromAddressSinceAsync(
                ipAddress, DateTime.UtcNow - RateLimitWindow, cancellationToken);

            if (recentCount >= RateLimitCount)
            {
                _logger.LogWarning(
                    "Rate-limited contact submission from {IpAddress} ({Count} in the last hour).",
                    ipAddress, recentCount);

                return ContactSubmitResult.Failure(
                    "You have sent several messages recently. Please try again later.");
            }
        }

        var entity = new ContactMessage
        {
            Name = name.Trim(),
            Email = email.Trim(),
            Subject = string.IsNullOrWhiteSpace(subject) ? null : subject.Trim(),
            Message = message.Trim(),
            IpAddress = ipAddress
        };

        await _unitOfWork.ContactMessages.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Stored contact message {MessageId} from {Email}.", entity.Id, entity.Email);

        return ContactSubmitResult.Success();
    }

    public async Task<PagedResult<ContactMessageDto>> GetInboxAsync(
        string? searchTerm, bool? isRead, bool includeArchived, int pageNumber, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var page = await _unitOfWork.ContactMessages.GetInboxAsync(
            searchTerm, isRead, includeArchived, pageNumber, pageSize, cancellationToken);

        return page.Map(m => m.ToDto());
    }

    public async Task<ContactMessageDto?> GetByIdAsync(
        int id, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.ContactMessages.GetByIdAsync(id, cancellationToken);
        return entity?.ToDto();
    }

    public async Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.ContactMessages.GetByIdAsync(id, cancellationToken);
        if (entity is null || entity.IsRead)
        {
            return;
        }

        entity.IsRead = true;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> SetArchivedAsync(
        int id, bool archived, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.ContactMessages.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        entity.IsArchived = archived;

        // Archiving is an explicit "dealt with" action, so it implies read.
        if (archived)
        {
            entity.IsRead = true;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _unitOfWork.ContactMessages.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _unitOfWork.ContactMessages.Remove(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted contact message {MessageId}.", id);
        return true;
    }

    public Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default) =>
        _unitOfWork.ContactMessages.GetUnreadCountAsync(cancellationToken);

    public async Task<IReadOnlyList<ContactMessageDto>> GetRecentAsync(
        int count, CancellationToken cancellationToken = default)
    {
        var messages = await _unitOfWork.ContactMessages.GetRecentAsync(count, cancellationToken);
        return messages.Select(m => m.ToDto()).ToList();
    }
}
