using Library.Domain.SharedKernel;

namespace Library.Domain.Lending;

/// <summary>
/// Доменний сервіс: перевіряє, чи може читач отримати книгу.
/// Правило охоплює кілька агрегатів (Reader + його Loan), тому не належить жодному з них.
/// </summary>
public sealed class LoanIssuingService(LendingPolicy policy)
{
    public Loan Issue(Reader reader, IReadOnlyCollection<Loan> activeLoans, Guid bookId, DateTime now)
    {
        var today = DateOnly.FromDateTime(now);

        if (reader.IsBlocked)
            throw new DomainException("Читача заблоковано, видача книг неможлива.");

        if (activeLoans.Count >= policy.MaxActiveLoans)
            throw new DomainException(
                $"Перевищено ліміт одночасних видач ({policy.MaxActiveLoans}).");

        if (activeLoans.Any(l => l.IsOverdue(today)))
            throw new DomainException("Читач має прострочені книги. Спочатку їх потрібно повернути.");

        if (activeLoans.Any(l => l.BookId == bookId))
            throw new DomainException("Читач уже має примірник цієї книги.");

        return Loan.Issue(reader.Id, bookId, now, policy);
    }
}
