using InnovaCode.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnovaCode.Data.Configurations;

internal class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CorporateName)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(c => c.TradeName)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(c => c.Cnpj)
            .IsRequired()
            .HasMaxLength(18);

        builder.Property(c => c.Phone)
            .HasMaxLength(18);

        builder.Property(c => c.Email)
            .HasMaxLength(150);
    }
}
