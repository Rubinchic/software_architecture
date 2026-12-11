using System.ComponentModel.DataAnnotations;

namespace Library.Application.Lending;

/// <summary>
/// Налаштування правил видачі з конфігурації (секція "Lending" в appsettings.json).
/// Значення за замовчуванням збігаються з попередніми константами.
/// </summary>
public sealed class LendingOptions
{
    public const string SectionName = "Lending";

    [Range(1, 10)]
    public int MaxActiveLoans { get; init; } = 3;

    [Range(1, 90)]
    public int LoanPeriodDays { get; init; } = 14;

    [Range(typeof(decimal), "0", "1000")]
    public decimal FinePerDay { get; init; } = 5m;

    /// <summary>Кількість днів прострочки без штрафу (0 - без пільгового періоду).</summary>
    [Range(0, 30)]
    public int GraceDays { get; init; }

    /// <summary>Максимальна сума штрафу (null - без обмеження).</summary>
    [Range(typeof(decimal), "1", "100000")]
    public decimal? MaxFine { get; init; }
}
