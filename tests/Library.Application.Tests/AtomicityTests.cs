using Library.Application.Catalog;
using Library.Application.Common;
using Library.Application.Lending;
using Library.Domain.Catalog;
using Library.Domain.Lending;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Application.Tests;

/// <summary>Бізнес-операція повинна зберігатися повністю або не зберігатися зовсім.</summary>
public class AtomicityTests
{
    private static readonly DateTime Now = new(2026, 11, 1, 10, 0, 0);

    /// <summary>Імітація збою сховища під час збереження видачі.</summary>
    private sealed class FailingLoanRepository : ILoanRepository
    {
        public Task<Loan?> GetByIdAsync(LoanId id, CancellationToken ct = default) => Task.FromResult<Loan?>(null);

        public Task<IReadOnlyList<Loan>> GetActiveByReaderAsync(ReaderId readerId, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<Loan>>([]);

        public void Add(Loan loan) => throw new InvalidOperationException("Збій сховища під час збереження видачі");
    }

    [Fact]
    public async Task Failed_loan_issue_does_not_reserve_a_copy()
    {
        using var provider = TestContainer.Build(overrides: s => s.AddScoped<ILoanRepository, FailingLoanRepository>());

        BookDetailsDto book;
        ReaderRegisteredDto reader;
        using (var scope = provider.CreateScope())
        {
            book = await scope.ServiceProvider.GetRequiredService<ICatalogService>()
                .AddBookAsync(new AddBookCommand("9780132350884", "Clean Code", "R. Martin", 2008, 1));
            reader = await scope.ServiceProvider.GetRequiredService<IReaderRegistrationService>()
                .RegisterAsync(new RegisterReaderCommand("Іван Петренко", "ivan@example.com"));
        }

        using (var scope = provider.CreateScope())
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => scope.ServiceProvider
                .GetRequiredService<ILoanService>().IssueAsync(new IssueLoanCommand(reader.Id, book.Id)));
        }

        // Видачу не збережено, отже примірник має залишитися вільним
        using (var scope = provider.CreateScope())
        {
            var after = await scope.ServiceProvider.GetRequiredService<ICatalogService>().GetBookAsync(book.Id);
            Assert.Equal(1, after.AvailableCopies);
        }
    }

    [Fact]
    public async Task Changes_are_invisible_until_unit_of_work_commits()
    {
        using var provider = TestContainer.Build();
        using var request = provider.CreateScope();
        var book = Book.Create(Isbn.Create("9780132350884"), "Clean Code", "R. Martin", 2008, 1, Now);

        request.ServiceProvider.GetRequiredService<IBookRepository>().Add(book);

        using (var other = provider.CreateScope())
            Assert.Null(await other.ServiceProvider.GetRequiredService<IBookRepository>().GetByIdAsync(book.Id));

        await request.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();

        using (var other = provider.CreateScope())
            Assert.NotNull(await other.ServiceProvider.GetRequiredService<IBookRepository>().GetByIdAsync(book.Id));
    }

    [Fact]
    public async Task Commit_is_all_or_nothing_when_database_rejects_one_change()
    {
        using var provider = TestContainer.Build();
        var existing = Book.Create(Isbn.Create("9780132350884"), "Clean Code", "R. Martin", 2008, 2, Now);
        using (var scope = provider.CreateScope())
        {
            scope.ServiceProvider.GetRequiredService<IBookRepository>().Add(existing);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
        }

        using (var scope = provider.CreateScope())
        {
            var books = scope.ServiceProvider.GetRequiredService<IBookRepository>();
            (await books.GetByIdAsync(existing.Id))!.TakeCopy();                      // зміна 1 - коректна
            books.Add(Book.Create(Isbn.Create("9780132350884"), "Дублікат", "X", 2008, 1, Now)); // зміна 2 - той самий ISBN

            await Assert.ThrowsAnyAsync<Exception>(
                () => scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync());
        }

        // Транзакцію відкочено повністю: перша зміна теж не збереглась
        using (var scope = provider.CreateScope())
        {
            var book = await scope.ServiceProvider.GetRequiredService<IBookRepository>().GetByIdAsync(existing.Id);
            Assert.Equal(2, book!.AvailableCopies);
        }
    }
}
