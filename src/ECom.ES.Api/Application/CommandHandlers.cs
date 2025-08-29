using ECom.ES.Domain;
using ECom.ES.Infrastructure;

namespace ECom.ES.Application;

public interface ICommandHandler<T> where T : ICommand
{
    Task HandleAsync(T cmd);
}

public class CreateOrderHandler : ICommandHandler<CreateOrder>
{
    private readonly IEventStore _store;
    private readonly IEventBus _bus;

    public CreateOrderHandler(IEventStore store, IEventBus bus) { _store = store; _bus = bus; }

    public async Task HandleAsync(CreateOrder cmd)
    {
        var events = Order.Handle(cmd).ToList();
        await _store.AppendAsync(cmd.OrderId, events);
        await _bus.PublishAsync(events);
    }
}

public class AddItemHandler : ICommandHandler<AddItem>
{
    private readonly IEventStore _store;
    private readonly IEventBus _bus;

    public AddItemHandler(IEventStore store, IEventBus bus) { _store = store; _bus = bus; }

    public async Task HandleAsync(AddItem cmd)
    {
        var stream = await _store.LoadAsync(cmd.OrderId);
        if (stream.Count == 0) throw new InvalidOperationException("Order not found.");

        var order = Order.From(stream);
        var events = order.Handle(cmd).ToList();

        await _store.AppendAsync(cmd.OrderId, events);
        await _bus.PublishAsync(events);
    }
}

public class PayOrderHandler : ICommandHandler<PayOrder>
{
    private readonly IEventStore _store;
    private readonly IEventBus _bus;

    public PayOrderHandler(IEventStore store, IEventBus bus) { _store = store; _bus = bus; }

    public async Task HandleAsync(PayOrder cmd)
    {
        var stream = await _store.LoadAsync(cmd.OrderId);
        if (stream.Count == 0) throw new InvalidOperationException("Order not found.");

        var order = Order.From(stream);
        var events = order.Handle(cmd).ToList();

        await _store.AppendAsync(cmd.OrderId, events);
        await _bus.PublishAsync(events);
    }
}