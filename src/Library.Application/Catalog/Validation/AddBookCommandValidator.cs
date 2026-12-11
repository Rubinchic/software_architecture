using FluentValidation;
using Library.Application.Common;
using Library.Domain.Catalog;
using Library.Domain.SharedKernel;

namespace Library.Application.Catalog.Validation;

/// <summary>
/// Правила для команди «додати книгу». Виконуються до запуску use-case.
/// Інваріанти агрегата Book (наприклад, кількість примірників > 0) домен однаково перевіряє сам.
/// </summary>
public sealed class AddBookCommandValidator : AbstractValidator<AddBookCommand>
{
    public AddBookCommandValidator(IBookRepository books, IClock clock)
    {
        // --- синтаксичні перевірки: формат, порожні значення, довжина, діапазони
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Вкажіть назву книги.")
            .MaximumLength(300).WithMessage("Назва не може бути довшою за 300 символів.");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("Вкажіть автора.")
            .MaximumLength(200).WithMessage("Ім'я автора не може бути довшим за 200 символів.");

        RuleFor(x => x.Copies)
            .InclusiveBetween(1, 1000).WithMessage("Кількість примірників має бути від 1 до 1000.");

        // --- семантична перевірка: залежить від поточної дати
        RuleFor(x => x.Year)
            .GreaterThanOrEqualTo(1450).WithMessage("Рік видання не може бути раніше 1450 року.")
            .LessThanOrEqualTo(_ => clock.Today.Year)
            .WithMessage(_ => $"Рік видання не може бути пізніше {clock.Today.Year} року.");

        // --- ISBN: формат → контрольна цифра (правило домену) → унікальність (потрібен доступ до даних)
        RuleFor(x => x.Isbn)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть ISBN.")
            .Must(BeValidIsbn).WithMessage("Некоректний ISBN: потрібно 13 цифр із правильною контрольною цифрою.")
            .MustAsync(async (isbn, ct) => !await books.ExistsWithIsbnAsync(Isbn.Create(isbn), ct))
            .WithMessage(x => $"Книга з ISBN {x.Isbn} вже є в каталозі.");
    }

    /// <summary>Повторно використовує фабрику Value Object, щоб не дублювати алгоритм перевірки.</summary>
    private static bool BeValidIsbn(string isbn)
    {
        try { Isbn.Create(isbn); return true; }
        catch (DomainException) { return false; }
    }
}
