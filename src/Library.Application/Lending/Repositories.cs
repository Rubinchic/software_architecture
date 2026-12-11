using Library.Domain.Lending;

namespace Library.Application.Lending;

/// <summary>Колекція читачів бібліотеки.</summary>
public interface IReaderRepository
{
    Task<Reader?> GetByIdAsync(ReaderId id, CancellationToken ct = default);
    Task<bool> ExistsWithEmailAsync(Email email, CancellationToken ct = default);
    void Add(Reader reader);
}

/// <summary>Колекція видач.</summary>
public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(LoanId id, CancellationToken ct = default);
    Task<IReadOnlyList<Loan>> GetActiveByReaderAsync(ReaderId readerId, CancellationToken ct = default);
    void Add(Loan loan);
}
