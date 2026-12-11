namespace Library.Application.Catalog;

// DTO - прості незмінні структури без логіки і без посилань на доменні типи.
// Кожен описує дані для свого сценарію, тому полів рівно стільки, скільки потрібно клієнту.

/// <summary>Вхідні дані сценарію «додати книгу».</summary>
public sealed record AddBookCommand(string Isbn, string Title, string Author, int Year, int Copies);

/// <summary>Рядок у списку книг каталогу.</summary>
public sealed record BookSummaryDto(Guid Id, string Title, string Author, int AvailableCopies);

/// <summary>Повна картка книги.</summary>
public sealed record BookDetailsDto(
    Guid Id, string Isbn, string Title, string Author, int Year, int TotalCopies, int AvailableCopies);
