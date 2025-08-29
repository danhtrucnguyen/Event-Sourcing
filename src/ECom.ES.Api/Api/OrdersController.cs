using ECom.ES.Application;
using ECom.ES.Domain;
using ECom.ES.ReadModel;
using Microsoft.AspNetCore.Mvc;

namespace ECom.ES.Api;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly CreateOrderHandler _create;
    private readonly AddItemHandler _add;
    private readonly PayOrderHandler _pay;
    private readonly IOrderReadModel _read;

    public OrdersController(CreateOrderHandler c, AddItemHandler a, PayOrderHandler p, IOrderReadModel r)
    {
        _create = c; _add = a; _pay = p; _read = r;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        await _create.HandleAsync(new CreateOrder(dto.OrderId));
        return CreatedAtAction(nameof(Get), new { orderId = dto.OrderId }, new { dto.OrderId });
    }

    [HttpPost("{orderId}/items")]
    public async Task<IActionResult> AddItem(string orderId, [FromBody] AddItemDto dto)
    {
        await _add.HandleAsync(new AddItem(orderId, dto.Product, dto.Quantity, dto.UnitPrice));
        return Ok();
    }

    [HttpPost("{orderId}/pay")]
    public async Task<IActionResult> Pay(string orderId, [FromBody] PayOrderDto dto)
    {
        await _pay.HandleAsync(new PayOrder(orderId, dto.Amount));
        return Ok();
    }

    [HttpGet("{orderId}")]
    public IActionResult Get(string orderId)
    {
        var vm = _read.Get(orderId);
        if (vm is null) return NotFound();
        return Ok(vm);
    }

    public record CreateOrderDto(string OrderId);
    public record AddItemDto(string Product, int Quantity, decimal UnitPrice);
    public record PayOrderDto(decimal Amount);
}

/*POST http://localhost:5000/api/orders
{
  "OrderId": "ORD-1001"
}

POST http://localhost:5000/api/orders/ORD-1001/items

{
  "Product": "Sneaker Shoes",
  "Quantity": 2,
  "UnitPrice": 59.9
}

{
  "Product": "T-Shirt",
  "Quantity": 1,
  "UnitPrice": 19.5
}

POST http://localhost:5000/api/orders/ORD-1001/pay
{
  "Amount": 139.3
}
GET http://localhost:5000/api/orders/ORD-1001
*/

