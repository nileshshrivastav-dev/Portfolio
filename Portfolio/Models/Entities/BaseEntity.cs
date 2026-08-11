namespace Portfolio.Models.Entities;

/// <summary>
/// Common shape for every persisted entity. Timestamps are written by
/// <see cref="Data.ApplicationDbContext"/> on SaveChanges, never by callers.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}

/// <summary>
/// Implemented by entities the admin can order by hand on the public site.
/// </summary>
public interface IOrderedEntity
{
    int DisplayOrder { get; set; }
}
