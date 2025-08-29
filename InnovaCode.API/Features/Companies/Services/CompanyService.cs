
using InnovaCode.API.Features.Companies.Mappers;
using InnovaCode.API.Features.Companies.Requests;
using InnovaCode.API.Features.Companies.Responses;
using InnovaCode.Core.Models;
using InnovaCode.Domain;

namespace InnovaCode.API.Features.Companies.Services;

public class CompanyService
{
    private readonly IRepositoryBase<Company> _repo;

    public CompanyService(IRepositoryBase<Company> repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CompanyResponse>> GetCompaniesAsync(int skip, int take)
    {
        var companies = await _repo.GetAsync(skip, take);
        return CompanyMapper.EntityListToResponseList(companies);
    }

    public async Task<CompanyResponse?> GetCompanyByIdAsync(Guid id)
    {
        var company = await _repo.GetByIdAsync(id);
        if (company is null) return null;

        return CompanyMapper.EntityResponse(company);
    }

    public async Task<Company> CreateAsync(CompanyRequest request)
    {
        var company = new Company(
            Guid.NewGuid(),
            request.CorporateName,
            request.TradeName,
            request.Cnpj,
            request.Phone,
            request.Email
        );
        await _repo.AddAsync(company);
        return company;
    }

    public async Task<CompanyResponse?> UpdateCompanyAsync(CompanyEditRequest request)
    {
        var company = await _repo.GetByIdAsync(request.Id);
        if (company is null) return null;

        company.UpdateCompany(request.CorporateName, request.TradeName, request.Cnpj, request.Phone, request.Email);

        await _repo.UpdateAsync(company);

        return CompanyMapper.EntityResponse(company);
    }

    public async Task<bool> DeleteCompanyAsync(Guid id)
    {
        var company = await _repo.GetByIdAsync(id);
        if (company is null) return false;

        await _repo.DeleteAsync(company);
        return true;
    }
}
