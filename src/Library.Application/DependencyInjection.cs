using FluentValidation;
using Library.Application.Catalog;
using Library.Application.Catalog.Validation;
using Library.Application.Catalog.Contracts;
using Library.Application.Common.Caching;
using Library.Application.Events;
using Library.Application.Lending;
using Library.Domain.Lending;
using Library.Domain.Lending.Fines;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Library.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Сценарії використання: Scoped - один екземпляр на HTTP-запит
        // Каталог: сам сервіс + декоратор із кешуванням читання (cache-aside)
        services.AddScoped<CatalogService>();
        services.AddScoped<ICatalogService>(sp => ActivatorUtilities.CreateInstance<CachedCatalogService>(
            sp, sp.GetRequiredService<CatalogService>()));
        services.AddScoped<ICatalogApi, CatalogApi>();
        services.AddScoped<IReaderRegistrationService, ReaderRegistrationService>();
        services.AddScoped<ILoanService, LoanService>();
        services.AddScoped<ILoanQueryService, LoanQueryService>();

        // Конфігурація замість статичних констант; помилка в налаштуваннях - падіння при старті
        services.AddOptions<LendingOptions>()
            .BindConfiguration(LendingOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<CacheOptions>()
            .BindConfiguration(CacheOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Доменні правила будуються з конфігурації. Singleton: незмінні та без стану
        services.AddSingleton(sp => CreateLendingPolicy(sp.GetRequiredService<IOptions<LendingOptions>>().Value));
        services.AddSingleton(sp => CreateFinePolicy(sp.GetRequiredService<IOptions<LendingOptions>>().Value));
        services.AddSingleton<LoanIssuingService>();

        // Валідатори команд. Scoped, бо семантичні правила звертаються до репозиторіїв
        services.AddValidatorsFromAssemblyContaining<AddBookCommandValidator>(ServiceLifetime.Scoped);

        services.AddEventHandlers();
        return services;
    }

    private static LendingPolicy CreateLendingPolicy(LendingOptions o) => new(o.MaxActiveLoans, o.LoanPeriodDays);

    /// <summary>Збирає тариф штрафу з декораторів відповідно до налаштувань.</summary>
    private static IFinePolicy CreateFinePolicy(LendingOptions o)
    {
        IFinePolicy policy = new DailyFinePolicy(Money.Uah(o.FinePerDay));
        if (o.GraceDays > 0)
            policy = new GracePeriodFinePolicy(o.GraceDays, policy);
        if (o.MaxFine is { } max)
            policy = new CappedFinePolicy(Money.Uah(max), policy);
        return policy;
    }

    /// <summary>
    /// Реєструє всі реалізації IEventHandler&lt;T&gt; зі збірки Application.
    /// Transient: обробники не мають стану і не повинні жити довше за обробку події.
    /// </summary>
    private static void AddEventHandlers(this IServiceCollection services)
    {
        var handlerTypes = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false });

        foreach (var type in handlerTypes)
        foreach (var @interface in type.GetInterfaces()
                     .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEventHandler<>)))
        {
            services.AddTransient(@interface, type);
        }
    }
}
