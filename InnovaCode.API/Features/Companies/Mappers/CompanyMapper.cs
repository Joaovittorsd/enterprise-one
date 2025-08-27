using InnovaCode.API.Features.Companies.Responses;
using InnovaCode.Domain;

namespace InnovaCode.API.Features.Companies.Mappers;

public static class CompanyMapper
{
    internal static ICollection<CompanyResponse> EntityListToResponseList(IEnumerable<Company> companies)
    {
        return companies.Select(EntityResponse).ToList();
    }

    internal static CompanyResponse EntityResponse(Company company)
    {
        return new CompanyResponse(
            company.Id, 
            company.CorporateName, 
            company.TradeName, 
            company.Cnpj
        );
    }
}
