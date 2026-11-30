using EntityFramework_Session04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFramework_Session04.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FullName).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(256);
        builder.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(25);
        builder.Property(x => x.HireDate).HasColumnType("date").IsRequired();
        builder.HasData(
            new Manager { Id = 1, FullName = "Cairo Branch Manager", Email = "cairo.manager@bank.test", PhoneNumber = "01000000001", HireDate = new DateTime(2015, 1, 1) },
            new Manager { Id = 2, FullName = "Alexandria Branch Manager", Email = "alexandria.manager@bank.test", PhoneNumber = "01000000002", HireDate = new DateTime(2016, 1, 1) });
    }
}
