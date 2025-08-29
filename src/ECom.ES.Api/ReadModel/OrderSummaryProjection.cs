using ECom.ES.Domain;
using ECom.ES.Infrastructure;

namespace ECom.ES.ReadModel;

public record OrderLine(string Product, int Qty, decimal Price);
public record OrderSummary(string OrderId, List<OrderLine> Items, decimal Total, bool IsPaid);

public interface IOrderReadModel
{
    OrderSummary? Get(string orderId);
}

public class OrderSummaryProjection : IOrderReadModel
{
    private readonly Dictionary<string, OrderSummary> _view = new();

    public OrderSummary? Get(string orderId) => _view.TryGetValue(orderId, out var v) ? v : null;

    public OrderSummaryProjection(IEventBus bus)
    {
        bus.Subscribe<OrderCreated>(On);
        bus.Subscribe<ItemAdded>(On);
        bus.Subscribe<OrderPaid>(On);
    }

    private Task On(OrderCreated e)
    {
        _view[e.OrderId] = new OrderSummary(e.OrderId, new(), 0m, false);
        return Task.CompletedTask;
    }

    private Task On(ItemAdded e)
    {
        var v = Ensure(e.OrderId);
        v.Items.Add(new OrderLine(e.Product, e.Quantity, e.UnitPrice));
        _view[e.OrderId] = v with { Total = v.Items.Sum(x => x.Qty * x.Price) };
        return Task.CompletedTask;
    }

    private Task On(OrderPaid e)
    {
        var v = Ensure(e.OrderId);
        _view[e.OrderId] = v with { IsPaid = true };
        return Task.CompletedTask;
    }

    private OrderSummary Ensure(string id)
    {
        if (!_view.TryGetValue(id, out var v))
            v = new OrderSummary(id, new(), 0m, false);
        return v;
    }
}