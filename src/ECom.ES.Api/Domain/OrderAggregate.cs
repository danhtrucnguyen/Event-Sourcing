using System.Linq;

namespace ECom.ES.Domain;

public class Order
{
    public string Id { get; private set; } = "";
    private readonly List<(string Product, int Qty, decimal Price)> _lines = new();
    public bool IsPaid { get; private set; }
    public decimal Total => _lines.Sum(l => l.Qty * l.Price);

    // Rehydrate from event stream
    public static Order From(IEnumerable<IEvent> events)
    {
        var o = new Order();
        foreach (var e in events) o.Apply(e);
        return o;
    }

    private void Apply(IEvent e)
    {
        switch (e)
        {
            case OrderCreated oc:
                Id = oc.OrderId;
                break;
            case ItemAdded ia:
                _lines.Add((ia.Product, ia.Quantity, ia.UnitPrice));
                break;
            case OrderPaid:
                IsPaid = true;
                break;
        }
    }

    // Business rules -> events
    public static IEnumerable<IEvent> Handle(CreateOrder cmd)
    {
        yield return new OrderCreated(cmd.OrderId);
    }

    public IEnumerable<IEvent> Handle(AddItem cmd)
    {
        if (IsPaid) throw new InvalidOperationException("Order already paid.");
        if (cmd.Quantity <= 0 || cmd.UnitPrice <= 0) throw new ArgumentException("Invalid item.");

        yield return new ItemAdded(cmd.OrderId, cmd.Product, cmd.Quantity, cmd.UnitPrice);
    }

    public IEnumerable<IEvent> Handle(PayOrder cmd)
    {
        if (IsPaid) throw new InvalidOperationException("Order already paid.");
        if (cmd.Amount < Total) throw new InvalidOperationException("Insufficient payment.");
        yield return new OrderPaid(cmd.OrderId, cmd.Amount);
    }
}