using InnovaCode.Data.Context;
using InnovaCode.Data.Repositories.Abstractions;
using InnovaCode.Domain;

namespace InnovaCode.Data.Repositories;

public class CompanyRepository : RepositoryBase<Company>, ICompanyRepository
{
    public CompanyRepository(AppDbContext appDbContext) : base(appDbContext) 
    {
    }
}
