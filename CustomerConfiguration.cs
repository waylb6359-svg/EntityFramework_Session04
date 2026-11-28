using EntityFramework_Session04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFramework_Session04.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NationalId).IsRequired().HasMaxLength(30);
        builder.HasIndex(x => x.NationalId).IsUnique();
        builder.Property(x => x.DateOfBirth).HasColumnType("date").IsRequired();
        builder.Property(x => x.FullName).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(256);
        builder.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(25);
        builder.Property(x => x.Address).IsRequired().HasMaxLength(250);
        builder.Property(x => x.CustomerType).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.HasData(
            new Customer { Id = 1, NationalId = "29001011234567", DateOfBirth = new DateTime(1990, 1, 1), FullName = "Ahmed Ali", Email = "ahmed.ali@example.com", PhoneNumber = "01011111111", Address = "Cairo", CustomerType = CustomerType.Individual },
            new Customer { Id = 2, NationalId = "30001011234568", DateOfBirth = new DateTime(2000, 1, 1), FullName = "Nile Trading LLC", Email = "contact@niletrading.example", PhoneNumber = "01022222222", Address = "Alexandria", CustomerType = CustomerType.Business },
            new Customer { Id = 3, NationalId = "29505051234569", DateOfBirth = new DateTime(1995, 5, 5), FullName = "Mona Ahmed", Email = "mona.ahmed@example.com", PhoneNumber = "01033333333", Address = "Giza", CustomerType = CustomerType.Individual });
    }
}
