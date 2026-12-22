using System.Linq.Expressions;
using Portfolio.Models.Entities;
using Portfolio.Repositories;

namespace Portfolio.Services;

public interface ISkillService : IContentService<Skill>
{
    Task<IReadOnlyList<Skill>> GetAllWithCategoryAsync(CancellationToken cancellationToken = default);

    Task<bool> NameExistsAsync(
        string name, int? excludeId = null, CancellationToken cancellationToken = default);
}

public class SkillService : ContentServiceBase<Skill>, ISkillService
{
    public SkillService(IUnitOfWork unitOfWork, ILogger<SkillService> logger)
        : base(unitOfWork, logger)
    {
    }

    protected override IRepository<Skill> Repository => UnitOfWork.Skills;

    public override Task<IReadOnlyList<Skill>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.Skills.GetAllWithCategoryAsync(cancellationToken);

    public Task<IReadOnlyList<Skill>> GetAllWithCategoryAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.Skills.GetAllWithCategoryAsync(cancellationToken);

    public Task<bool> NameExistsAsync(
        string name, int? excludeId = null, CancellationToken cancellationToken = default) =>
        UnitOfWork.Skills.NameExistsAsync(name, excludeId, cancellationToken);

    protected override Expression<Func<Skill, bool>> BuildSearchPredicate(string searchTerm) =>
        s => s.Name.Contains(searchTerm);
}

public interface ISkillCategoryService : IContentService<SkillCategory>
{
    Task<IReadOnlyList<SkillCategory>> GetWithSkillsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Categories still holding skills cannot be removed — the caller should surface
    /// this as a validation message rather than a failed delete.
    /// </summary>
    Task<bool> HasSkillsAsync(int categoryId, CancellationToken cancellationToken = default);

    Task<bool> NameExistsAsync(string name, int? excludeId, CancellationToken cancellationToken = default);
}

public class SkillCategoryService : ContentServiceBase<SkillCategory>, ISkillCategoryService
{
    public SkillCategoryService(IUnitOfWork unitOfWork, ILogger<SkillCategoryService> logger)
        : base(unitOfWork, logger)
    {
    }

    protected override IRepository<SkillCategory> Repository => UnitOfWork.SkillCategories;

    public override Task<IReadOnlyList<SkillCategory>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.SkillCategories.GetOrderedAsync(cancellationToken);

    public Task<IReadOnlyList<SkillCategory>> GetWithSkillsAsync(
        CancellationToken cancellationToken = default) =>
        UnitOfWork.SkillCategories.GetWithSkillsAsync(cancellationToken);

    public Task<bool> NameExistsAsync(string name, int? excludeId, CancellationToken cancellationToken = default) =>
        Repository.AnyAsync(c => c.Name == name && c.Id != excludeId, cancellationToken);

    public Task<bool> HasSkillsAsync(int categoryId, CancellationToken cancellationToken = default) =>
        UnitOfWork.SkillCategories.HasSkillsAsync(categoryId, cancellationToken);

    protected override Expression<Func<SkillCategory, bool>> BuildSearchPredicate(string searchTerm) =>
        c => c.Name.Contains(searchTerm);

    public override async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        // Guard here as well as in the controller: the FK is Restrict, so letting this
        // through would surface as a database exception rather than a clear message.
        if (await HasSkillsAsync(id, cancellationToken))
        {
            Logger.LogWarning("Refused to delete skill category {CategoryId}: it still has skills.", id);
            return false;
        }

        return await base.DeleteAsync(id, cancellationToken);
    }
}
