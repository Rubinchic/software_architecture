using Library.Application.Catalog;
using Library.Application.Common;
using Library.Application.Lending;
using Library.Application.Notifications;
using Library.Application.Reporting;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Application.Tests;

/// <summary>Наскрізний сценарій через справжні DI-реєстрації Application та Infrastructure.</summary>
public class LendingScenarioTests
{
    private readonly FakeClock _clock = new();
    private readonly FakeNotificationSender _mail = new();
    private readonly IServiceScope _scope;

    public LendingScenarioTests()
    {
        var provider = TestContainer.Build(overrides: services =>
        {
            services.AddSingleton<IClock>(_clock);
            services.AddSingleton<INotificationSender>(_mail);
        });
        _scope = provider.CreateScope();
    }

    private T Get<T>() where T : notnull => _scope.ServiceProvider.GetRequiredService<T>();

    [Fact]
    public async Task Overdue_return_triggers_all_event_reactions()
    {
        var book = await Get<ICatalogService>().AddBookAsync(
            new AddBookCommand("9780134685991", "The Pragmatic Programmer", "D. Thomas", 2019, 1));
        var reader = await Get<IReaderRegistrationService>().RegisterAsync(
            new RegisterReaderCommand("Іван Петренко", "ivan@example.com"));
        var loan = await Get<ILoanService>().IssueAsync(new IssueLoanCommand(reader.Id, book.Id));

        _clock.Now = _clock.Now.AddDays(17); // 3 дні прострочки
        await Get<ILoanService>().ReturnAsync(loan.Id);

        // реакція 1: примірник повернувся в каталог
        Assert.Equal(1, (await Get<ICatalogService>().GetBookAsync(book.Id)).AvailableCopies);
        // реакція 2: листи читачу
        Assert.Equal(["Ласкаво просимо до бібліотеки", "Книгу видано", "Нараховано штраф"],
            _mail.Sent.Select(m => m.Subject));
        // реакція 3: статистика
        var stats = Get<IStatisticsReader>().Get();
        Assert.Equal((1, 1, 1, 1, 15m),
            (stats.BooksAdded, stats.ReadersRegistered, stats.LoansIssued, stats.LoansReturned, stats.FinesTotal));
    }
}
