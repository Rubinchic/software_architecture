using Library.Domain.Lending;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Persistence.Configurations;

internal sealed class ReaderConfiguration : IEntityTypeConfiguration<Reader>
{
    public void Configure(EntityTypeBuilder<Reader> builder)
    {
        builder.ToTable("Readers");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasConversion(id => id.Value, value => new ReaderId(value));

        builder.Property(r => r.FullName).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Email).HasConversion(e => e.Value, value => Email.Create(value)).HasMaxLength(254);
        builder.HasIndex(r => r.Email).IsUnique();

        builder.Ignore(r => r.DomainEvents);
    }
}
