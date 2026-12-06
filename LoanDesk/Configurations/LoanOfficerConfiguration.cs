using LoanDesk.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanDesk.Configurations;

public class LoanOfficerConfiguration : IEntityTypeConfiguration<LoanOfficer>
{
    public void Configure(EntityTypeBuilder<LoanOfficer> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(x => x.Email)
             .IsUnique();

        builder.Property(x => x.EmployeeCode)
            .IsRequired()
            .HasMaxLength(30);
    }
}
