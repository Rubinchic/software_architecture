using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Library.Application.Catalog;
using Microsoft.AspNetCore.Hosting;
using Library.Application.Common.Caching;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.Sqlite;

namespace Library.Application.Tests;

/// <summary>Повний конвеєр ASP.NET Core: фільтр валідації спрацьовує до use-case і повертає 400.</summary>
public class ApiValidationTests : IDisposable
{
    private readonly string _connectionString = $"Data Source=api-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
    private readonly SqliteConnection _keepAlive;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ApiValidationTests()
    {
        _keepAlive = new SqliteConnection(_connectionString);
        _keepAlive.Open();
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("ConnectionStrings:Library", _connectionString);
            b.ConfigureTestServices(s => s.AddSingleton<ICacheStore, InMemoryCacheStore>());
        });
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Invalid_command_returns_structured_400_and_use_case_is_not_executed()
    {
        var response = await _client.PostAsJsonAsync("/api/catalog/books",
            new { isbn = "9780134685990", title = "", author = "D. Thomas", year = 2019, copies = 0 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var errors = body.GetProperty("errors");
        Assert.True(errors.TryGetProperty("isbn", out _));
        Assert.True(errors.TryGetProperty("title", out _));
        Assert.True(errors.TryGetProperty("copies", out _));

        var books = await _client.GetFromJsonAsync<List<BookSummaryDto>>("/api/catalog/books");
        Assert.Empty(books!);
    }

    [Fact]
    public async Task Duplicate_isbn_returns_400_instead_of_422()
    {
        var book = new { isbn = "9780134685991", title = "The Pragmatic Programmer", author = "D. Thomas", year = 2019, copies = 1 };
        Assert.Equal(HttpStatusCode.Created, (await _client.PostAsJsonAsync("/api/catalog/books", book)).StatusCode);

        var response = await _client.PostAsJsonAsync("/api/catalog/books", book);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
        _keepAlive.Dispose();
    }
}
