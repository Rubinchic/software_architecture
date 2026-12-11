using Library.Domain.Lending;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Persistence.Configurations;

internal sealed class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("Loans");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).HasConversion(id => id.Value, value => new LoanId(value));
        builder.Property(l => l.ReaderId).HasConversion(id => id.Value, value => new ReaderId(value));

        // BookId - посилання на інший bounded context, тому без зовнішнього ключа
        builder.HasIndex(l => new { l.ReaderId, l.ReturnedOn });

        builder.Property(l => l.Fine).HasConversion(m => m.Amount, value => new Money(value));

        builder.Ignore(l => l.IsActive);
        builder.Ignore(l => l.DomainEvents);
    }
}
