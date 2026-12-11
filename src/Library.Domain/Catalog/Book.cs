using Library.Domain.SharedKernel;

namespace Library.Domain.Catalog;

/// <summary>Агрегат контексту Catalog: книга та її фонд примірників.</summary>
public sealed class Book : AggregateRoot<BookId>
{
    public Isbn Isbn { get; private set; }
    public string Title { get; private set; }
    public string Author { get; private set; }
    public int PublicationYear { get; private set; }
    public int TotalCopies { get; private set; }
    public int AvailableCopies { get; private set; }

    // Імена параметрів збігаються з властивостями: ORM відновлює агрегат через цей конструктор,
    // тому домену не потрібен публічний або порожній конструктор
    private Book(BookId id, Isbn isbn, string title, string author, int publicationYear, int totalCopies)
    {
        Id = id;
        Isbn = isbn;
        Title = title;
        Author = author;
        PublicationYear = publicationYear;
        TotalCopies = totalCopies;
        AvailableCopies = totalCopies;
    }

    public static Book Create(Isbn isbn, string title, string author, int year, int copies, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Назва книги є обов'язковою.");
        if (string.IsNullOrWhiteSpace(author))
            throw new DomainException("Автор книги є обов'язковим.");
        if (year < 1450 || year > now.Year)
            throw new DomainException("Некоректний рік видання.");
        if (copies < 1)
            throw new DomainException("Кількість примірників повинна бути більшою за нуль.");

        var book = new Book(BookId.New(), isbn, title.Trim(), author.Trim(), year, copies);
        book.Raise(new BookAddedToCatalogEvent(book.Id, copies, now));
        return book;
    }

    public void AddCopies(int count)
    {
        if (count < 1)
            throw new DomainException("Можна додати лише додатну кількість примірників.");

        TotalCopies += count;
        AvailableCopies += count;
    }

    /// <summary>Резервує один примірник для видачі читачу.</summary>
    public void TakeCopy()
    {
        if (AvailableCopies == 0)
            throw new DomainException($"Немає вільних примірників книги «{Title}».");

        AvailableCopies--;
    }

    public void ReturnCopy()
    {
        if (AvailableCopies == TotalCopies)
            throw new DomainException("Усі примірники книги вже перебувають у бібліотеці.");

        AvailableCopies++;
    }
}
