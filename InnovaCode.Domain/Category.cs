using InnovaCode.Core.Models;

namespace InnovaCode.Domain;

public class Category : Entity
{
    public Guid CategoryGroupId { get; private set; }
    public string Code { get; private set; }
    public string Description { get; private set; }
    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; private set; }

    public virtual CategoryGroup? CategoryGroups { get; set; }

    public Category(Guid id, Guid categoryGroupId, string code, string description) : base(id)
    {
        CategoryGroupId = categoryGroupId;
        Code = code;
        Description = description;
        IsActive = true;
        CreatedAt = DateTime.Now;
    }

    public void UpdateCategory(Guid categoryGroupId, string code, string description, bool isActive)
    {
        CategoryGroupId = categoryGroupId;
        Code = code;
        Description = description;
        IsActive = isActive;
        UpdatedAt = DateTime.Now;
    }
}
