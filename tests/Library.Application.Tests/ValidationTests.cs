using FluentValidation;
using Library.Application.Catalog;
using Library.Application.Common;
using Library.Application.Lending;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Application.Tests;

/// <summary>Правила FluentValidation на прикладному рівні - без HTTP, через той самий DI-контейнер.</summary>
public class ValidationTests : IDisposable
{
    private readonly FakeClock _clock = new() { Now = new DateTime(2026, 11, 1) };
    private readonly ServiceProvider _provider;
    private readonly IServiceScope _scope;

    public ValidationTests()
    {
        _provider = TestContainer.Build(overrides: s => s.AddSingleton<IClock>(_clock));
        _scope = _provider.CreateScope();
    }

    private T Get<T>() where T : notnull => _scope.ServiceProvider.GetRequiredService<T>();

    private static AddBookCommand Book(string isbn = "9780134685991", string title = "The Pragmatic Programmer",
        int year = 2019, int copies = 2) => new(isbn, title, "D. Thomas", year, copies);

    [Fact]
    public async Task Valid_command_passes()
    {
        var result = await Get<IValidator<AddBookCommand>>().ValidateAsync(Book());
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task All_syntax_errors_are_returned_at_once()
    {
        var result = await Get<IValidator<AddBookCommand>>().ValidateAsync(Book(title: "", copies: -5));

        Assert.Equal(["Title", "Copies"], result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData("978-0-13-468599-1", true)]   // дефіси допустимі
    [InlineData("9780134685990", false)]      // неправильна контрольна цифра
    [InlineData("12345", false)]
    public async Task Isbn_checksum_is_validated(string isbn, bool valid)
    {
        var result = await Get<IValidator<AddBookCommand>>().ValidateAsync(Book(isbn: isbn));
        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task Publication_year_cannot_be_in_the_future_relative_to_clock()
    {
        var validator = Get<IValidator<AddBookCommand>>();

        var result = await validator.ValidateAsync(Book(year: 2027));

        var error = Assert.Single(result.Errors);
        Assert.Equal("Рік видання не може бути пізніше 2026 року.", error.ErrorMessage);
    }

    [Fact]
    public async Task Duplicate_isbn_is_rejected_using_database()
    {
        await Get<ICatalogService>().AddBookAsync(Book());

        var result = await Get<IValidator<AddBookCommand>>().ValidateAsync(Book(isbn: "978-0-13-468599-1"));

        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("вже є в каталозі"));
    }

    [Fact]
    public async Task Duplicate_email_is_rejected_case_insensitively()
    {
        await Get<IReaderRegistrationService>().RegisterAsync(new RegisterReaderCommand("Перший Читач", "reader@example.com"));

        var result = await Get<IValidator<RegisterReaderCommand>>()
            .ValidateAsync(new RegisterReaderCommand("Другий Читач", "Reader@Example.com"));

        var error = Assert.Single(result.Errors);
        Assert.Equal("Email", error.PropertyName);
    }

    public void Dispose()
    {
        _scope.Dispose();
        _provider.Dispose();
    }
}
