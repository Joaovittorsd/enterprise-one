namespace InnovaCode.API.Features.Companies.Responses;

public record CompanyResponse(
    Guid Id,
    string CorporateName,
    string TradeName,
    string Cnpj
);