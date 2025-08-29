using InnovaCode.Core.Models;

namespace InnovaCode.Domain;

public class Company : Entity
{
    public string CorporateName { get; private set; }
    public string TradeName { get; private set; }
    public string Cnpj { get; private set; }
    public string? Phone { get; private set; }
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
