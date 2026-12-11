using Library.Domain.SharedKernel;

namespace Library.Domain.Lending;

/// <summary>Value Object: сума в гривнях.</summary>
public sealed record Money(decimal Amount)
{
    public static readonly Money Zero = new(0m);

    public static Money Uah(decimal amount) =>
        amount < 0 ? throw new DomainException("Сума не може бути від'ємною.") : new Money(amount);

    public Money Multiply(int factor) => Uah(Amount * factor);

    public override string ToString() => $"{Amount:0.00} грн";
}
