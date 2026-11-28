using EntityFramework_Session04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFramework_Session04.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasKey(x => x.Code);
        builder.Property(x => x.Code).HasColumnType("varchar(10)").HasMaxLength(10).IsRequired();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(120);
        builder.Property(x => x.Address).IsRequired().HasMaxLength(250);
        builder.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(25);
        builder.HasOne(x => x.Manager)
            .WithOne(x => x.ManagedBranch)
            .HasForeignKey<Branch>(x => x.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasData(
            new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "Cairo", PhoneNumber = "0220000001", ManagerId = 1 },
            new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "Alexandria", PhoneNumber = "0330000002", ManagerId = 2 });
    }
}
