namespace Library.Domain.Lending.Fines;

/// <summary>Новий тариф: штраф не може перевищувати максимальну суму.</summary>
public sealed class CappedFinePolicy(Money max, IFinePolicy inner) : IFinePolicy
{
    public Money Calculate(DateOnly dueOn, DateOnly returnedOn)
    {
        var fine = inner.Calculate(dueOn, returnedOn);
        return fine.Amount > max.Amount ? max : fine;
    }
}
