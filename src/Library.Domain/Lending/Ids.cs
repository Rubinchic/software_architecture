namespace Library.Domain.Lending;

public readonly record struct ReaderId(Guid Value)
{
    public static ReaderId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}

public readonly record struct LoanId(Guid Value)
{
    public static LoanId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
