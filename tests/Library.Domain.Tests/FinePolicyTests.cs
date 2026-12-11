using Library.Domain.Lending;
using Library.Domain.Lending.Fines;

namespace Library.Domain.Tests;

public class FinePolicyTests
{
    private static readonly DateOnly Due = new(2026, 11, 15);

    // LSP: кожна реалізація IFinePolicy має виконувати однаковий контракт,
    // тому Loan може працювати з будь-якою з них без перевірок типу.
    public static TheoryData<IFinePolicy> AllPolicies() =>
    [
        TestPolicies.DailyFine,
        new GracePeriodFinePolicy(3, TestPolicies.DailyFine),
        new CappedFinePolicy(Money.Uah(20m), TestPolicies.DailyFine),
        new CappedFinePolicy(Money.Uah(20m), new GracePeriodFinePolicy(3, TestPolicies.DailyFine)),
    ];

    [Theory]
    [MemberData(nameof(AllPolicies))]
    public void Contract_no_fine_when_returned_on_time(IFinePolicy policy)
    {
        Assert.Equal(0m, policy.Calculate(Due, Due).Amount);
        Assert.Equal(0m, policy.Calculate(Due, Due.AddDays(-5)).Amount);
    }

    [Theory]
    [MemberData(nameof(AllPolicies))]
    public void Contract_fine_is_never_negative_and_grows_with_delay(IFinePolicy policy)
    {
        var week = policy.Calculate(Due, Due.AddDays(7)).Amount;
        var month = policy.Calculate(Due, Due.AddDays(30)).Amount;

        Assert.True(week >= 0);
        Assert.True(month >= week);
    }

    [Fact]
    public void Grace_period_skips_first_days() =>
        Assert.Equal(10m, new GracePeriodFinePolicy(3, TestPolicies.DailyFine).Calculate(Due, Due.AddDays(5)).Amount);

    [Fact]
    public void Capped_policy_limits_fine() =>
        Assert.Equal(20m, new CappedFinePolicy(Money.Uah(20m), TestPolicies.DailyFine).Calculate(Due, Due.AddDays(30)).Amount);

    [Fact]
    public void Loan_uses_any_policy_without_changes()
    {
        var reader = Reader.Register("Іван", Email.Create("ivan@example.com"), new DateTime(2026, 11, 1));
        var loan = new LoanIssuingService(TestPolicies.Lending).Issue(reader, [], Guid.NewGuid(), new DateTime(2026, 11, 1));

        loan.Return(new DateTime(2026, 11, 20), new GracePeriodFinePolicy(3, TestPolicies.DailyFine));

        Assert.Equal(10m, loan.Fine.Amount); // 5 днів прострочки - 3 пільгових = 2 * 5 грн
    }
}
