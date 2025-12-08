using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SisAzul.Domain.Entities;

namespace SisAzul.Infrastructure.Database.EntitiesConfiguration;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Phone).HasMaxLength(15).IsRequired();
        // builder.Property(c => c.Address).HasMaxLength(100).IsRequired();
        //builder.Property(c => c.Address.City).HasMaxLength(50).IsRequired();
        //builder.Property(c => c.Address.State).HasMaxLength(50).IsRequired();
        //builder.Property(c => c.Address.ZipCode).HasMaxLength(10).IsRequired();
        //builder.Property(c => c.Address.Country).HasMaxLength(50).IsRequired();
    }
}
