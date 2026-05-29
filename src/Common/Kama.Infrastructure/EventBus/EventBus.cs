using Kama.Application.EventBus;
using MassTransit;

namespace Kama.Infrastructure.EventBus;

internal sealed class EventBus(IBus bus) : IEventBus
{
    public async Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default) where T : class
    {
        await bus.Publish(integrationEvent, cancellationToken);
    }
}
