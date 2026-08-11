using Microsoft.AspNetCore.Mvc;
using Portfolio.Services;
using Portfolio.ViewModels.Admin;

namespace Portfolio.Areas.Admin.Controllers;

/// <summary>
/// The contact-form inbox. Messages are read-only records — they can be marked read,
/// archived or deleted, but never edited.
/// </summary>
public class MessagesController : AdminControllerBase
{
    private readonly IContactService _contactService;

    public MessagesController(IContactService contactService) => _contactService = contactService;

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        string? filter,
        bool includeArchived = false,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Messages";

        bool? isRead = filter switch
        {
            "read" => true,
            "unread" => false,
            _ => null
        };

        var results = await _contactService.GetInboxAsync(
            search, isRead, includeArchived, page, AdminPageSize, cancellationToken);

        return View(new MessageListViewModel
        {
            Page = results,
            SearchTerm = search,
            IsRead = isRead,
            IncludeArchived = includeArchived,
            UnreadCount = await _contactService.GetUnreadCountAsync(cancellationToken)
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var message = await _contactService.GetByIdAsync(id, cancellationToken);
        if (message is null)
        {
            return NotFound();
        }

        // Opening a message is what marks it read.
        await _contactService.MarkAsReadAsync(id, cancellationToken);

        ViewData["Title"] = message.Subject ?? "Message";

        return View(new MessageDetailsViewModel { Message = message });
    }

    [HttpPost]
    public async Task<IActionResult> Archive(
        int id, bool archived = true, CancellationToken cancellationToken = default)
    {
        if (await _contactService.SetArchivedAsync(id, archived, cancellationToken))
        {
            ShowSuccess(archived ? "The message has been archived." : "The message has been restored.");
        }
        else
        {
            ShowError("That message no longer exists.");
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (await _contactService.DeleteAsync(id, cancellationToken))
        {
            ShowSuccess("The message has been deleted.");
        }
        else
        {
            ShowError("That message no longer exists.");
        }

        return RedirectToAction(nameof(Index));
    }
}
