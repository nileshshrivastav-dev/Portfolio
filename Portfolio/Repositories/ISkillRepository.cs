using Portfolio.Models.Entities;

namespace Portfolio.Repositories;

public interface ISkillRepository : IRepository<Skill>
{
    /// <summary>All skills with their category loaded, ordered for display.</summary>
    Task<IReadOnlyList<Skill>> GetAllWithCategoryAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Skill>> GetFeaturedAsync(
        int count, CancellationToken cancellationToken = default);

    Task<bool> NameExistsAsync(
        string name, int? excludeId = null, CancellationToken cancellationToken = default);
}

public interface ISkillCategoryRepository : IRepository<SkillCategory>
{
    /// <summary>Categories with their skills, both ordered by DisplayOrder.</summary>
    Task<IReadOnlyList<SkillCategory>> GetWithSkillsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SkillCategory>> GetOrderedAsync(CancellationToken cancellationToken = default);

    /// <summary>Blocks deletion of a category that still has skills attached.</summary>
    Task<bool> HasSkillsAsync(int categoryId, CancellationToken cancellationToken = default);
}
