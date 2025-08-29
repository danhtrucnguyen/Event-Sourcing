namespace ECom.ES.Domain;

public interface ICommand { }

public record CreateOrder(string OrderId) : ICommand;
public record AddItem(string OrderId, string Product, int Quantity, decimal UnitPrice) : ICommand;
public record PayOrder(string OrderId, decimal Amount) : ICommand;