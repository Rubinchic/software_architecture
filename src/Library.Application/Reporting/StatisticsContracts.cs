namespace Library.Application.Reporting;

public sealed record LibraryStatistics(
    int BooksAdded, int CopiesAdded, int ReadersRegistered,
    int LoansIssued, int LoansReturned, decimal FinesTotal);

/// <summary>Запис статистики. Потрібен лише обробнику подій.</summary>
public interface IStatisticsWriter
{
    void Update(Func<LibraryStatistics, LibraryStatistics> change);
}

/// <summary>Читання статистики. Потрібне лише для звітів (контролер).</summary>
public interface IStatisticsReader
{
    LibraryStatistics Get();
}
