namespace Library.Application.Common;

/// <summary>
/// Одиниця роботи: накопичує зміни, зроблені через репозиторії в межах бізнес-операції,
/// і зберігає їх атомарно - усі разом в одній транзакції або жодної.
/// </summary>
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct = default);
}
