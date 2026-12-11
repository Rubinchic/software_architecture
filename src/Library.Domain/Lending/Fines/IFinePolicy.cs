namespace Library.Domain.Lending.Fines;

/// <summary>
/// Стратегія нарахування штрафу за прострочене повернення.
/// Контракт: результат ніколи не від'ємний, а при поверненні вчасно дорівнює нулю.
/// </summary>
public interface IFinePolicy
{
    Money Calculate(DateOnly dueOn, DateOnly returnedOn);
}
