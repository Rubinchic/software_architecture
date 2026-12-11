using Library.Application.Common;
using Library.Application.Events;
using Library.Application.Lending.Ports;
using Library.Domain.Lending;
using Library.Domain.Lending.Fines;
using Library.Domain.SharedKernel;

namespace Library.Application.Lending;

/// <summary>Одна відповідальність: життєвий цикл видачі (видати / повернути).</summary>
public sealed class LoanService(
    IReaderRepository readers,
    ILoanRepository loans,
    ICatalogGateway catalog,
    IUnitOfWork unitOfWork,
    LoanIssuingService issuingService,
    IFinePolicy finePolicy,
    IClock clock,
    IEventBus events) : ILoanService
{
    public async Task<LoanIssuedDto> IssueAsync(IssueLoanCommand cmd, CancellationToken ct = default)
    {
        var reader = await readers.GetByIdAsync(new ReaderId(cmd.ReaderId), ct)
                     ?? throw new NotFoundException("Читача", cmd.ReaderId);

        var book = await catalog.GetLendableBookAsync(cmd.BookId, ct)
                   ?? throw new NotFoundException("Книгу", cmd.BookId);

        var activeLoans = await loans.GetActiveByReaderAsync(reader.Id, ct);
        var loan = issuingService.Issue(reader, activeLoans, book.BookId, clock.Now);

        if (!await catalog.ReserveCopyAsync(book.BookId, ct))
            throw new DomainException($"Немає вільних примірників: {book.DisplayName}.");

        loans.Add(loan);

        // Одна транзакція: і зменшення вільних примірників, і нова видача
        await unitOfWork.SaveChangesAsync(ct);
        await events.PublishDomainEventsAsync(loan, ct);
        return loan.ToIssuedDto(book.DisplayName);
    }

    public async Task<LoanReturnedDto> ReturnAsync(Guid loanId, CancellationToken ct = default)
    {
        var loan = await loans.GetByIdAsync(new LoanId(loanId), ct)
                   ?? throw new NotFoundException("Видачу", loanId);

        loan.Return(clock.Now, finePolicy);
        await unitOfWork.SaveChangesAsync(ct);
        await events.PublishDomainEventsAsync(loan, ct);

        var book = await catalog.GetLendableBookAsync(loan.BookId, ct);
        return loan.ToReturnedDto(book?.DisplayName ?? "—");
    }
}
