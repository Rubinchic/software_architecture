namespace Library.Application.Lending;

public sealed record RegisterReaderCommand(string FullName, string Email);

public sealed record IssueLoanCommand(Guid ReaderId, Guid BookId);

/// <summary>Результат реєстрації. Службовий стан читача (блокування) назовні не передається.</summary>
public sealed record ReaderRegisteredDto(Guid Id, string FullName, string Email);

/// <summary>Результат видачі: що видано і до якої дати повернути.</summary>
public sealed record LoanIssuedDto(Guid Id, string Book, DateOnly IssuedOn, DateOnly DueOn);

/// <summary>Результат повернення: дата, прострочка і штраф.</summary>
public sealed record LoanReturnedDto(Guid Id, string Book, DateOnly ReturnedOn, int DaysOverdue, decimal Fine);

/// <summary>Активна видача в кабінеті читача.</summary>
public sealed record ActiveLoanDto(Guid Id, string Book, DateOnly IssuedOn, DateOnly DueOn, bool IsOverdue);
