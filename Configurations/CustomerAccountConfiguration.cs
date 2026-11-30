using EntityFramework_Session04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFramework_Session04.Configurations;

public class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
{
    public void Configure(EntityTypeBuilder<CustomerAccount> builder)
    {
        builder.HasKey(x => new { x.CustomerId, x.AccountNumber });
        builder.Property(x => x.OwnershipType).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.OwnershipStartDate).HasColumnType("date").IsRequired();
        builder.Property(x => x.AccountStatus).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.HasOne(x => x.Customer)
            .WithMany(x => x.CustomerAccounts)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Account)
            .WithMany(x => x.CustomerAccounts)
            .HasForeignKey(x => x.AccountNumber)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasData(
            new CustomerAccount { CustomerId = 1, AccountNumber = "2001-CUR", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2015, 4, 1), AccountStatus = AccountStatus.Active },
            new CustomerAccount { CustomerId = 2, AccountNumber = "3000-BUS", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2019, 6, 15), AccountStatus = AccountStatus.Active });
    }
}
