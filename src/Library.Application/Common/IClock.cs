namespace Library.Application.Common;

/// <summary>Абстракція часу. Єдине джерело поточної дати для всієї системи.</summary>
public interface IClock
{
    DateTime Now { get; }

    DateOnly Today => DateOnly.FromDateTime(Now);
}
