using Library.Application.Events;
using Library.Application.Lending;
using Library.Domain.Lending;

namespace Library.Application.Notifications;

/// <summary>Вітальний лист після реєстрації читача.</summary>
public sealed class SendWelcomeEmailHandler(IReaderRepository readers, INotificationSender sender)
    : IEventHandler<ReaderRegisteredEvent>
{
    public async Task HandleAsync(ReaderRegisteredEvent e, CancellationToken ct = default)
    {
        var reader = await readers.GetByIdAsync(e.ReaderId, ct);
        if (reader is null) return;

        await sender.SendAsync(reader.Email.Value, "Ласкаво просимо до бібліотеки",
            $"{reader.FullName}, ваш читацький квиток активовано.", ct);
    }
}

/// <summary>Нагадування про строк повернення після видачі книги.</summary>
public sealed class SendDueDateReminderHandler(IReaderRepository readers, INotificationSender sender)
    : IEventHandler<BookLoanedEvent>
{
    public async Task HandleAsync(BookLoanedEvent e, CancellationToken ct = default)
    {
        var reader = await readers.GetByIdAsync(e.ReaderId, ct);
        if (reader is null) return;

        await sender.SendAsync(reader.Email.Value, "Книгу видано",
            $"Поверніть книгу до {e.DueOn:dd.MM.yyyy}.", ct);
    }
}

/// <summary>Повідомлення про штраф, якщо книгу повернуто із запізненням.</summary>
public sealed class SendFineNoticeHandler(IReaderRepository readers, INotificationSender sender)
    : IEventHandler<BookReturnedEvent>
{
    public async Task HandleAsync(BookReturnedEvent e, CancellationToken ct = default)
    {
        if (e.Fine.Amount == 0) return;

        var reader = await readers.GetByIdAsync(e.ReaderId, ct);
        if (reader is null) return;

        await sender.SendAsync(reader.Email.Value, "Нараховано штраф",
            $"За прострочене повернення нараховано {e.Fine}.", ct);
    }
}
