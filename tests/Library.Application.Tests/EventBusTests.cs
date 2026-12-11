using Library.Application.Events;
using Library.Domain.SharedKernel;
using Library.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Application.Tests;

public class EventBusTests
{
    private sealed record SomethingHappened(DateTime OccurredAt) : IDomainEvent;

    private sealed class RecordingHandler(List<string> log, string name) : IEventHandler<SomethingHappened>
    {
        public Task HandleAsync(SomethingHappened e, CancellationToken ct = default)
        {
            log.Add(name);
            return Task.CompletedTask;
        }
    }

    private sealed class FailingHandler : IEventHandler<SomethingHappened>
    {
        public Task HandleAsync(SomethingHappened e, CancellationToken ct = default) =>
            throw new InvalidOperationException("boom");
    }

    private static IEventBus CreateBus(Action<IServiceCollection> register)
    {
        // Шина створюється контейнером так само, як у застосунку, а не через new
        var services = new ServiceCollection().AddLogging().AddInProcessEventBus();
        register(services);
        return services.BuildServiceProvider(validateScopes: true).CreateScope()
            .ServiceProvider.GetRequiredService<IEventBus>();
    }

    [Fact]
    public async Task Event_is_delivered_to_every_handler()
    {
        var log = new List<string>();
        var bus = CreateBus(s =>
        {
            s.AddSingleton<IEventHandler<SomethingHappened>>(new RecordingHandler(log, "A"));
            s.AddSingleton<IEventHandler<SomethingHappened>>(new RecordingHandler(log, "B"));
        });

        await bus.PublishAsync(new SomethingHappened(DateTime.UtcNow));

        Assert.Equal(["A", "B"], log);
    }

    [Fact]
    public async Task Failing_handler_does_not_stop_other_handlers()
    {
        var log = new List<string>();
        var bus = CreateBus(s =>
        {
            s.AddSingleton<IEventHandler<SomethingHappened>>(new FailingHandler());
            s.AddSingleton<IEventHandler<SomethingHappened>>(new RecordingHandler(log, "B"));
        });

        await bus.PublishAsync(new SomethingHappened(DateTime.UtcNow));

        Assert.Equal(["B"], log);
    }

    [Fact]
    public async Task Event_without_handlers_is_ignored()
    {
        var bus = CreateBus(_ => { });

        var ex = await Record.ExceptionAsync(() => bus.PublishAsync(new SomethingHappened(DateTime.UtcNow)));

        Assert.Null(ex);
    }
}
