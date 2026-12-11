using FluentValidation;
using Library.Domain.Lending;

namespace Library.Application.Lending.Validation;

public sealed class RegisterReaderCommandValidator : AbstractValidator<RegisterReaderCommand>
{
    public RegisterReaderCommandValidator(IReaderRepository readers)
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Вкажіть ПІБ читача.")
            .MinimumLength(2).WithMessage("ПІБ має містити щонайменше 2 символи.")
            .MaximumLength(200).WithMessage("ПІБ не може бути довшим за 200 символів.");

        // Семантична перевірка з доступом до даних: email має бути унікальним.
        // Порівнюється нормалізоване значення (Email.Create переводить у нижній регістр).
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть email.")
            .EmailAddress().WithMessage("Некоректна адреса електронної пошти.")
            .MustAsync(async (email, ct) => !await readers.ExistsWithEmailAsync(Email.Create(email), ct))
            .WithMessage(x => $"Читач з email {x.Email.Trim().ToLowerInvariant()} вже зареєстрований.");
    }
}
