namespace InnovaCode.API.Features.Companies.Requests;

public record CompanyEditRequest(
    Guid Id,
    string CorporateName,
    string TradeName,
    string Cnpj,
    string? Phone,
    string? Email
) : CompanyRequest(
    CorporateName,
    TradeName,
    Cnpj,
    Phone,
    Email
);