using InnovaCode.Core.Models;

namespace InnovaCode.Domain;

public class CategoryGroup : Entity
{
    public string Description { get; private set; }
    public bool IsActive { get; private set; } = true;

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public virtual ICollection<Category>? Categories { get; set; }

    public CategoryGroup(Guid id, string description) : base(id)
    {
        Description = description;
        IsActive = true;
        CreatedAt = DateTime.Now;
    }

    public void UpdateCategoryGroup(string description, bool isActive)
    {
        Description = description;
        IsActive = isActive;
        UpdatedAt = DateTime.Now;
    }
}
