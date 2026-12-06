using LoanDesk.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoanDesk.Configurations;

public class LoanProductConfiguration : IEntityTypeConfiguration<LoanProduct>
{
    public void Configure(EntityTypeBuilder<LoanProduct> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.InterestRate)
            .HasPrecision(5, 2);

        builder.Property(x => x.MinAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.MaxAmount)
            .HasPrecision(18, 2);
    }
}
