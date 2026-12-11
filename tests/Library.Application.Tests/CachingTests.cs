using Library.Application.Catalog;
using Library.Application.Common;
using Library.Application.Common.Caching;
using Library.Application.Lending;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Application.Tests;

/// <summary>Cache-aside для каталогу: читання з кешу, fallback до БД та інвалідація після змін.</summary>
public class CachingTests : IDisposable
{
    private readonly ServiceProvider _provider = TestContainer.Build();
    private InMemoryCacheStore Cache => (InMemoryCacheStore)_provider.GetRequiredService<ICacheStore>();

    /// <summary>Кожен виклик - окремий «HTTP-запит» зі своїм scope і DbContext.</summary>
    private async Task<T> InRequest<T>(Func<IServiceProvider, Task<T>> action)
    {
        using var scope = _provider.CreateScope();
        return await action(scope.ServiceProvider);
    }

    private Task<BookDetailsDto> AddBook(int copies = 2) => InRequest(sp => sp.GetRequiredService<ICatalogService>()
        .AddBookAsync(new AddBookCommand("9780132350884", "Clean Code", "R. Martin", 2008, copies)));

    private Task<BookDetailsDto> GetBook(Guid id) =>
        InRequest(sp => sp.GetRequiredService<ICatalogService>().GetBookAsync(id));

    /// <summary>Змінює БД в обхід застосунку - так видно, звідки насправді прийшли дані.</summary>
    private Task<int> RenameInDatabase(Guid id, string title) => InRequest(sp => sp.GetRequiredService<LibraryDbContext>()
        .Database.ExecuteSqlAsync($"UPDATE Books SET Title = {title} WHERE Id = {id.ToString().ToUpperInvariant()}"));

    [Fact]
    public async Task Second_read_is_served_from_cache()
    {
        var book = await AddBook();
        await GetBook(book.Id);                         // MISS: читання з БД і запис у кеш

        await RenameInDatabase(book.Id, "Змінено в БД");
        var second = await GetBook(book.Id);            // HIT: БД не читається

        Assert.Equal("Clean Code", second.Title);
        Assert.Contains(CatalogCacheKeys.Book(book.Id), Cache.Keys);
    }

    [Fact]
    public async Task Cache_is_invalidated_after_copies_are_added()
    {
        var book = await AddBook(copies: 1);
        await GetBook(book.Id);
        await InRequest(sp => sp.GetRequiredService<ICatalogService>().GetBooksAsync());

        await InRequest(sp => sp.GetRequiredService<ICatalogService>().AddCopiesAsync(book.Id, 2));

        Assert.Equal(3, (await GetBook(book.Id)).AvailableCopies);
        Assert.Contains(CatalogCacheKeys.BookList, Cache.Removed);
    }

    [Fact]
    public async Task Loan_issued_in_lending_context_invalidates_catalog_cache()
    {
        var book = await AddBook(copies: 2);
        Assert.Equal(2, (await GetBook(book.Id)).AvailableCopies);

        await InRequest(async sp =>
        {
            var reader = await sp.GetRequiredService<IReaderRegistrationService>()
                .RegisterAsync(new RegisterReaderCommand("Іван Петренко", "ivan@example.com"));
            return await sp.GetRequiredService<ILoanService>().IssueAsync(new IssueLoanCommand(reader.Id, book.Id));
        });

        // Видача змінює примірники через ICatalogApi, кеш при цьому ніхто явно не чистить -
        // це робить перехоплювач після коміту транзакції
        Assert.Equal(1, (await GetBook(book.Id)).AvailableCopies);
    }

    [Fact]
    public async Task When_cache_is_unavailable_data_is_read_from_database()
    {
        var book = await AddBook();
        Cache.Available = false;

        await RenameInDatabase(book.Id, "Актуальна назва");

        Assert.Equal("Актуальна назва", (await GetBook(book.Id)).Title);
    }

    [Fact]
    public async Task Missing_book_is_not_cached()
    {
        var id = Guid.NewGuid();

        await Assert.ThrowsAsync<NotFoundException>(() => GetBook(id));

        Assert.DoesNotContain(CatalogCacheKeys.Book(id), Cache.Keys);
    }

    public void Dispose() => _provider.Dispose();
}
