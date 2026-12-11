using Library.Application.Common.Caching;
using Library.Infrastructure;
using Library.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Application.Tests;

/// <summary>
/// Той самий контейнер, що й у застосунку (AddApplication + AddInfrastructure),
/// зі справжньою SQLite-базою в пам'яті та суворою валідацією графа залежностей.
/// </summary>
internal static class TestContainer
{
    public static ServiceProvider Build(
        IDictionary<string, string?>? settings = null,
        Action<IServiceCollection>? overrides = null)
    {
        // Окрема БД для кожного тесту. Існує, поки відкрите хоча б одне з'єднання,
        // тому keepAlive живе разом з контейнером і закривається при його Dispose
        var connectionString = $"Data Source=test-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        var keepAlive = new SqliteConnection(connectionString);
        keepAlive.Open();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Library"] = connectionString })
            .AddInMemoryCollection(settings ?? new Dictionary<string, string?>())
            .Build();

        var services = new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddSingleton(keepAlive)
            .AddLogging()
            .AddApplication()
            .AddInfrastructure();

        // Без зовнішнього Memcached: кожен тест має власний кеш у пам'яті
        services.AddSingleton<ICacheStore, InMemoryCacheStore>();

        overrides?.Invoke(services);

        var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true
        });
        provider.InitializeDatabaseAsync().GetAwaiter().GetResult();
        return provider;
    }
}
