using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public interface IProfileRepository : IRepository<Profile>
{
    /// <summary>
    /// The single profile row, tracked so the caller can edit and save it.
    /// Returns null only if the seeder has not run.
    /// </summary>
    Task<Profile?> GetProfileAsync(CancellationToken cancellationToken = default);

    /// <summary>Read-only copy for public pages; avoids change-tracking overhead.</summary>
    Task<Profile?> GetProfileReadOnlyAsync(CancellationToken cancellationToken = default);
}
