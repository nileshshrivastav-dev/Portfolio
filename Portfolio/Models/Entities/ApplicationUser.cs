using Microsoft.AspNetCore.Identity;

namespace Portfolio.Models.Entities;

/// <summary>
/// Identity user for the admin panel. The public site is anonymous, so the only
/// accounts that ever exist here are the portfolio owner's.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public DateTime? LastLoginAtUtc { get; set; }
}
