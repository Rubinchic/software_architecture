using Library.Application.Events;
using Library.Domain.Catalog;
using Library.Domain.Lending;

namespace Library.Application.Reporting;

/// <summary>Один споживач, що слухає події обох bounded context і веде статистику.</summary>
public sealed class StatisticsHandler(IStatisticsWriter store) :
    IEventHandler<BookAddedToCatalogEvent>,
    IEventHandler<ReaderRegisteredEvent>,
    IEventHandler<BookLoanedEvent>,
    IEventHandler<BookReturnedEvent>
{
    public Task HandleAsync(BookAddedToCatalogEvent e, CancellationToken ct = default) =>
        Apply(s => s with { BooksAdded = s.BooksAdded + 1, CopiesAdded = s.CopiesAdded + e.Copies });

    public Task HandleAsync(ReaderRegisteredEvent e, CancellationToken ct = default) =>
        Apply(s => s with { ReadersRegistered = s.ReadersRegistered + 1 });

    public Task HandleAsync(BookLoanedEvent e, CancellationToken ct = default) =>
        Apply(s => s with { LoansIssued = s.LoansIssued + 1 });

    public Task HandleAsync(BookReturnedEvent e, CancellationToken ct = default) =>
        Apply(s => s with { LoansReturned = s.LoansReturned + 1, FinesTotal = s.FinesTotal + e.Fine.Amount });

    private Task Apply(Func<LibraryStatistics, LibraryStatistics> change)
    {
        store.Update(change);
        return Task.CompletedTask;
    }
}
