namespace Library.Domain.Lending;

/// <summary>Правила видачі книг: ліміт одночасних видач і строк користування.</summary>
public sealed record LendingPolicy(int MaxActiveLoans, int LoanPeriodDays);
