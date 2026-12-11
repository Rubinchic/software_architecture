using Library.Application.Common;
using Library.Application.Events;
using Library.Application.Lending.Ports;
using Library.Domain.Lending;

namespace Library.Application.Lending.EventHandlers;

/// <summary>
/// Після повернення книги примірник стає знову доступним у каталозі.
/// Обробник - окрема бізнес-операція, тому сам фіксує свої зміни через Unit of Work.
/// </summary>
public sealed class ReturnCopyToCatalogHandler(ICatalogGateway catalog, IUnitOfWork unitOfWork)
    : IEventHandler<BookReturnedEvent>
{
    public async Task HandleAsync(BookReturnedEvent e, CancellationToken ct = default)
    {
        await catalog.ReturnCopyAsync(e.BookId, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
