using Portfolio.DTOs;
using Portfolio.Helpers;

namespace Portfolio.ViewModels.Admin;

public class MessageListViewModel
{
    public required PagedResult<ContactMessageDto> Page { get; init; }

    public string? SearchTerm { get; init; }

    /// <summary>Null = all, true = read only, false = unread only.</summary>
    public bool? IsRead { get; init; }

    public bool IncludeArchived { get; init; }

    public int UnreadCount { get; init; }

    public string CurrentFilter => IsRead switch
    {
        true => "read",
        false => "unread",
        _ => "all"
    };
}

public class MessageDetailsViewModel
{
    public required ContactMessageDto Message { get; init; }

    /// <summary>Pre-built mailto: link for the Reply button.</summary>
    public string ReplyMailto
    {
        get
        {
            var subject = string.IsNullOrWhiteSpace(Message.Subject)
                ? "Re: your message"
                : $"Re: {Message.Subject}";

            return $"mailto:{Uri.EscapeDataString(Message.Email)}"
                 + $"?subject={Uri.EscapeDataString(subject)}";
        }
    }
}
