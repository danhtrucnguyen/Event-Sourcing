namespace ECom.ES.Domain;

public interface IEvent
{
    DateTime OccurredOn { get; }
    string OrderId { get; }
}

public record OrderCreated(string OrderId) : IEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record ItemAdded(string OrderId, string Product, int Quantity, decimal UnitPrice) : IEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public record OrderPaid(string OrderId, decimal Amount) : IEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}