using FluentValidation;

namespace Library.Application.Lending.Validation;

/// <summary>
/// Лише перевірка формату. Існування читача і книги, ліміт видач, вільні примірники -
/// це бізнес-правила (404/422), їх перевіряє сценарій видачі та домен.
/// </summary>
public sealed class IssueLoanCommandValidator : AbstractValidator<IssueLoanCommand>
{
    public IssueLoanCommandValidator()
    {
        RuleFor(x => x.ReaderId).NotEmpty().WithMessage("Вкажіть читача.");
        RuleFor(x => x.BookId).NotEmpty().WithMessage("Вкажіть книгу.");
    }
}
