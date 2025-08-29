using InnovaCode.Data.Context;
using InnovaCode.Data.Repositories.Abstractions;
using InnovaCode.Domain;

namespace InnovaCode.Data.Repositories;

public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext appContext) : base(appContext)
    {
    }
}
