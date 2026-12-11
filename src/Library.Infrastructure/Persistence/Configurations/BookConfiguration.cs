using Library.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Persistence.Configurations;

/// <summary>Відображення агрегата Book на таблицю. Доменний клас про ORM нічого не знає.</summary>
internal sealed class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).HasConversion(id => id.Value, value => new BookId(value));

        // Value Object зберігається як рядок і відновлюється через фабрику з перевіркою
        builder.Property(b => b.Isbn).HasConversion(i => i.Value, value => Isbn.Create(value)).HasMaxLength(13);
        builder.HasIndex(b => b.Isbn).IsUnique();

        builder.Property(b => b.Title).HasMaxLength(300).IsRequired();
        builder.Property(b => b.Author).HasMaxLength(200).IsRequired();

        builder.Ignore(b => b.DomainEvents);
    }
}
