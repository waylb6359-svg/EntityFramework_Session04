using EntityFramework_Session04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFramework_Session04.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(x => x.AccountNumber);
        builder.Property(x => x.AccountNumber).HasColumnType("varchar(32)").HasMaxLength(32).IsRequired();
        builder.Property(x => x.AccountType).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.CurrentBalance).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.OpeningDate).HasColumnType("date").IsRequired();
        builder.Property(x => x.BranchCode).HasColumnType("varchar(10)").HasMaxLength(10).IsRequired();
        builder.HasOne(x => x.Branch)
            .WithMany(x => x.Accounts)
            .HasForeignKey(x => x.BranchCode)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasData(
            new Account { AccountNumber = "2001-CUR", AccountType = AccountType.Current, CurrentBalance = 15400m, OpeningDate = new DateTime(2015, 4, 1), BranchCode = "CAI-01" },
            new Account { AccountNumber = "3000-BUS", AccountType = AccountType.Business, CurrentBalance = 120000m, OpeningDate = new DateTime(2019, 6, 15), BranchCode = "ALX-01" });
    }
}
