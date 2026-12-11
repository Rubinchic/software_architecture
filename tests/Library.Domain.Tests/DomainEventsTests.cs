using Library.Domain.Catalog;
using Library.Domain.Lending;
using Library.Domain.Lending.Fines;

namespace Library.Domain.Tests;

public class DomainEventsTests
{
    private static readonly DateTime Now = new(2026, 11, 1, 10, 0, 0);

    [Fact]
    public void Registering_reader_raises_ReaderRegisteredEvent()
    {
        var reader = Reader.Register("Іван Петренко", Email.Create("ivan@example.com"), Now);

        var e = Assert.Single(reader.DomainEvents.OfType<ReaderRegisteredEvent>());
        Assert.Equal(reader.Id, e.ReaderId);
        Assert.Equal(Now, e.OccurredAt);
    }

    [Fact]
    public void Creating_book_raises_BookAddedToCatalogEvent()
    {
        var book = Book.Create(Isbn.Create("9780132350884"), "Clean Code", "Robert C. Martin", 2008, 3, Now);

        var e = Assert.Single(book.DomainEvents.OfType<BookAddedToCatalogEvent>());
        Assert.Equal(3, e.Copies);
    }

    [Fact]
    public void Returning_overdue_book_raises_event_with_fine()
    {
        var reader = Reader.Register("Іван Петренко", Email.Create("ivan@example.com"), Now);
        var loan = new LoanIssuingService(TestPolicies.Lending).Issue(reader, [], Guid.NewGuid(), Now);
        loan.ClearDomainEvents();

        loan.Return(Now.AddDays(16), TestPolicies.DailyFine);

        var e = Assert.Single(loan.DomainEvents.OfType<BookReturnedEvent>());
        Assert.Equal(10m, e.Fine.Amount);
        Assert.Equal(reader.Id, e.ReaderId);
    }
}
