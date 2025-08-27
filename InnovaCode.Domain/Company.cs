using InnovaCode.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace InnovaCode.Domain;

public class Company : Entity
{
    [StringLength(250)]
    public string CorporateName { get; private set; }
    [StringLength(250)]
    public string TradeName { get; private set; }
    [StringLength(18)]
    public string Cnpj { get; private set; }
    [StringLength(18)]
    public string? Phone { get; private set; }
    [StringLength(150)]
    public string? Email { get; private set; }

    public Company(Guid id, string corporateName, string tradeName, string cnpj, string? phone = null, string? email = null) : base(id)
    {
        CorporateName = corporateName;
        TradeName = tradeName;
        Cnpj = cnpj;
        Phone = phone;
        Email = email;
    }

    public void UpdateCompany(string corporateName, string tradeName, string cnpj, string phone, string email)
    {
        CorporateName = corporateName;
        TradeName = tradeName;
        Cnpj = cnpj;
        Phone = phone;
        Email = email;
    }
}
