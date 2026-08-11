using Portfolio.Helpers;

namespace Portfolio.ViewModels.Admin;

/// <summary>
/// Backing model for every admin index table: one page of rows plus the search box
/// state. The shared _AdminTable partial binds to this.
/// </summary>
public class AdminListViewModel<TItem>
{
    public required PagedResult<TItem> Page { get; init; }

    public string? SearchTerm { get; init; }

    /// <summary>Heading shown above the table, e.g. "Work experience".</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Controller that owns this section, used to build the action links.</summary>
    public string ControllerName { get; init; } = string.Empty;

    public string CreateButtonText { get; init; } = "Add new";

    public bool ShowSearch { get; init; } = true;

    /// <summary>Whether the section supports manual up/down reordering.</summary>
    public bool ShowReorder { get; init; } = true;

    /// <summary>Plural noun for the pager summary, e.g. "projects".</summary>
    public string ItemNoun { get; init; } = "records";

    public PagerModel Pager => PagerModel.From(
        Page, "Index", ControllerName, "Admin", Filters, ItemNoun);

    public AdminToolbarModel Toolbar => new()
    {
        Title = Title,
        ControllerName = ControllerName,
        CreateButtonText = CreateButtonText,
        SearchTerm = SearchTerm,
        ShowSearch = ShowSearch,
        TotalCount = Page.TotalCount
    };

    public AdminRowActionsModel RowActions(int id, string label, bool isFirst, bool isLast) => new()
    {
        Id = id,
        Label = label,
        ControllerName = ControllerName,
        SearchTerm = SearchTerm,
        PageNumber = Page.PageNumber,
        ShowReorder = ShowReorder,
        IsFirst = isFirst,
        IsLast = isLast
    };

    /// <summary>Filters to carry into the pager links.</summary>
    public IDictionary<string, string?> Filters =>
        string.IsNullOrWhiteSpace(SearchTerm)
            ? new Dictionary<string, string?>()
            : new Dictionary<string, string?> { ["search"] = SearchTerm };
}

/// <summary>One entry in the admin sidebar.</summary>
public class AdminNavItem
{
    public required string Controller { get; init; }
    public required string Text { get; init; }
    public required string Icon { get; init; }

    /// <summary>Count badge, e.g. unread messages. Null hides the badge.</summary>
    public int? Badge { get; init; }
}

/// <summary>Model for the sidebar partial: the items plus which one is current.</summary>
public class AdminNavViewModel
{
    public required IReadOnlyList<AdminNavItem> Items { get; init; }

    public string CurrentController { get; init; } = string.Empty;
}

/// <summary>Non-generic model for the heading, search box and create button.</summary>
public class AdminToolbarModel
{
    public string Title { get; init; } = string.Empty;
    public string ControllerName { get; init; } = string.Empty;
    public string CreateButtonText { get; init; } = "Add new";
    public string? SearchTerm { get; init; }
    public bool ShowSearch { get; init; } = true;
    public int TotalCount { get; init; }
}

/// <summary>Non-generic model for the edit / reorder / delete buttons on a table row.</summary>
public class AdminRowActionsModel
{
    public int Id { get; init; }

    /// <summary>Name shown in the delete confirmation, e.g. the project title.</summary>
    public string Label { get; init; } = string.Empty;

    public string ControllerName { get; init; } = string.Empty;
    public string? SearchTerm { get; init; }
    public int PageNumber { get; init; } = 1;
    public bool ShowReorder { get; init; } = true;

    /// <summary>Disables the up arrow on the first row and the down arrow on the last.</summary>
    public bool IsFirst { get; init; }

    public bool IsLast { get; init; }
}
