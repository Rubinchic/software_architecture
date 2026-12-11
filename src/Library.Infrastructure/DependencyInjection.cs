using Library.Application.Catalog;
using Library.Application.Common;
using Library.Application.Common.Caching;
using Library.Application.Events;
using Library.Application.Lending;
using Library.Application.Lending.Ports;
using Library.Application.Notifications;
using Library.Application.Reporting;
using Enyim.Caching.Configuration;
using Library.Infrastructure.Caching;
using Library.Infrastructure.Events;
using Library.Infrastructure.Integration;
using Library.Infrastructure.Notifications;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Repositories;
using Library.Infrastructure.Reporting;
using Library.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // EF Core + SQLite. DbContext, репозиторії та Unit of Work - Scoped:
        // у межах одного запиту всі вони працюють з тим самим контекстом і транзакцією
        services.AddDbContext<LibraryDbContext>((sp, options) => options
            .UseSqlite(sp.GetRequiredService<IConfiguration>().GetConnectionString("Library")
                       ?? throw new InvalidOperationException("Не задано рядок підключення 'Library'."))
            .AddInterceptors(sp.GetRequiredService<BookCacheInvalidationInterceptor>()));
        services.AddScoped<BookCacheInvalidationInterceptor>();
        services.AddScoped<IBookRepository, EfBookRepository>();
        services.AddScoped<IReaderRepository, EfReaderRepository>();
        services.AddScoped<ILoanRepository, EfLoanRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        // Адаптер між bounded context: Scoped, бо залежить від Scoped ICatalogApi
        services.AddScoped<ICatalogGateway, CatalogGatewayAdapter>();

        services.AddInProcessEventBus();
        services.AddMemcachedCache();

        // Без стану і потокобезпечні - Singleton
        services.AddSingleton<INotificationSender, LoggingNotificationSender>();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IClock, SystemClock>();

        // Один об'єкт статистики під двома інтерфейсами (ISP)
        services.AddSingleton<InMemoryStatisticsStore>();
        services.AddSingleton<IStatisticsWriter>(sp => sp.GetRequiredService<InMemoryStatisticsStore>());
        services.AddSingleton<IStatisticsReader>(sp => sp.GetRequiredService<InMemoryStatisticsStore>());

        return services;
    }

    /// <summary>
    /// Distributed-кеш на Memcached. Адреси серверів - із секції "Memcached" конфігурації.
    /// Короткі таймаути: якщо кеш недоступний, запит не повинен чекати довше, ніж читання з БД.
    /// </summary>
    private static IServiceCollection AddMemcachedCache(this IServiceCollection services)
    {
        services.AddEnyimMemcached(options =>
        {
            options.SocketPool = new SocketPoolOptions
            {
                ConnectionTimeout = TimeSpan.FromMilliseconds(500),
                ReceiveTimeout = TimeSpan.FromMilliseconds(500),
                DeadTimeout = TimeSpan.FromSeconds(10)
            };
        });
        services.AddOptions<MemcachedClientOptions>().BindConfiguration("Memcached");
        services.AddSingleton<ICacheStore, MemcachedCacheStore>();
        return services;
    }

    /// <summary>
    /// Шина подій окремим методом: її можна підключити й без решти інфраструктури (наприклад, у тестах),
    /// не знаючи про внутрішні класи EventDispatcher.
    /// </summary>
    public static IServiceCollection AddInProcessEventBus(this IServiceCollection services)
    {
        // Шина - на запит, диспетчер - новий для кожної публікації
        services.AddScoped<IEventBus, InProcessEventBus>();
        services.AddTransient(typeof(EventDispatcher<>));
        return services;
    }
}
