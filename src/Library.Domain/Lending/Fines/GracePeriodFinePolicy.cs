namespace Library.Domain.Lending.Fines;

/// <summary>
/// Новий тариф: перші N днів прострочки не штрафуються.
/// Доданий без жодної зміни в Loan чи DailyFinePolicy (декоратор над іншою стратегією).
/// </summary>
public sealed class GracePeriodFinePolicy(int graceDays, IFinePolicy inner) : IFinePolicy
{
    public Money Calculate(DateOnly dueOn, DateOnly returnedOn) =>
        inner.Calculate(dueOn.AddDays(graceDays), returnedOn);
}
