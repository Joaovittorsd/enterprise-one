using InnovaCode.Data.Context;
using InnovaCode.Data.Repositories.Abstractions;
using InnovaCode.Domain;

namespace InnovaCode.Data.Repositories;

public class CategoryGroupRepository : RepositoryBase<CategoryGroup>, ICategoryGroupRepository
{
    public CategoryGroupRepository(AppDbContext appContext) : base(appContext)
    {
    }
}
