using Library.Application.Catalog;
using Library.Application.Events;
using Library.Application.Lending;
using Library.Application.Reporting;
using Library.Domain.Lending;
using Library.Domain.Lending.Fines;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Library.Application.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void Container_graph_is_valid()
    {
        // ValidateOnBuild перевіряє, що кожну реєстрацію можна створити,
        // ValidateScopes - що Singleton не захоплює Scoped-залежності
        var ex = Record.Exception(() => TestContainer.Build());

        Assert.Null(ex);
    }

    [Fact]
    public void Scoped_services_are_shared_within_request_and_new_for_next_request()
    {
        using var provider = TestContainer.Build();
        using var request1 = provider.CreateScope();
        using var request2 = provider.CreateScope();

        var a = request1.ServiceProvider.GetRequiredService<IBookRepository>();
        var b = request1.ServiceProvider.GetRequiredService<IBookRepository>();
        var c = request2.ServiceProvider.GetRequiredService<IBookRepository>();

        Assert.Same(a, b);
        Assert.NotSame(a, c);
    }

    [Fact]
    public async Task Data_survives_between_requests_because_it_is_saved_to_database()
    {
        using var provider = TestContainer.Build();

        BookDetailsDto added;
        using (var request1 = provider.CreateScope())
            added = await request1.ServiceProvider.GetRequiredService<ICatalogService>()
                .AddBookAsync(new AddBookCommand("9780132350884", "Clean Code", "R. Martin", 2008, 1));

        using var request2 = provider.CreateScope();
        var found = await request2.ServiceProvider.GetRequiredService<ICatalogService>().GetBookAsync(added.Id);

        Assert.Equal("Clean Code", found.Title);
    }

    [Fact]
    public void Event_handlers_are_transient_and_statistics_is_singleton()
    {
        using var provider = TestContainer.Build();
        using var scope = provider.CreateScope();
        var sp = scope.ServiceProvider;

        Assert.NotSame(sp.GetServices<IEventHandler<BookLoanedEvent>>().First(),
                       sp.GetServices<IEventHandler<BookLoanedEvent>>().First());
        Assert.Same(sp.GetRequiredService<IStatisticsWriter>(), sp.GetRequiredService<IStatisticsReader>());
    }

    [Fact]
    public void Lending_rules_are_built_from_configuration()
    {
        using var provider = TestContainer.Build(new Dictionary<string, string?>
        {
            ["Lending:MaxActiveLoans"] = "1",
            ["Lending:GraceDays"] = "3",
            ["Lending:MaxFine"] = "20"
        });

        Assert.Equal(1, provider.GetRequiredService<LendingPolicy>().MaxActiveLoans);
        Assert.IsType<CappedFinePolicy>(provider.GetRequiredService<IFinePolicy>());

        var due = new DateOnly(2026, 11, 15);
        Assert.Equal(20m, provider.GetRequiredService<IFinePolicy>().Calculate(due, due.AddDays(30)).Amount);
    }

    [Fact]
    public void Invalid_configuration_is_rejected()
    {
        using var provider = TestContainer.Build(new Dictionary<string, string?>
        {
            ["Lending:MaxActiveLoans"] = "0"
        });

        var ex = Assert.Throws<OptionsValidationException>(
            () => provider.GetRequiredService<IOptions<LendingOptions>>().Value);
        Assert.Contains("MaxActiveLoans", ex.Message);
    }
}
