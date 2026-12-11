namespace Library.Domain.Lending.Fines;

/// <summary>Фіксована сума за кожен день прострочки (базовий тариф бібліотеки).</summary>
public sealed class DailyFinePolicy(Money perDay) : IFinePolicy
{
    public Money Calculate(DateOnly dueOn, DateOnly returnedOn)
    {
        var overdueDays = Math.Max(0, returnedOn.DayNumber - dueOn.DayNumber);
        return perDay.Multiply(overdueDays);
    }
}
