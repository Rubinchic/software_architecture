using Library.Domain.Lending;
using Library.Domain.Lending.Fines;

namespace Library.Domain.Tests;

/// <summary>Правила, з якими працюють тести (замість статичних Default у домені).</summary>
internal static class TestPolicies
{
    public static readonly LendingPolicy Lending = new(MaxActiveLoans: 3, LoanPeriodDays: 14);
    public static readonly IFinePolicy DailyFine = new DailyFinePolicy(Money.Uah(5m));
}
