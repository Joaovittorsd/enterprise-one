using System.ComponentModel.DataAnnotations;

namespace InnovaCode.API.Features.Companies.Requests;

public record CompanyRequest(
    [Required] string CorporateName,
    [Required] string TradeName,
    [Required] string Cnpj,
    string? Phone,
    string? Email
);