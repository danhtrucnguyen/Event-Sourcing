using ECom.ES.Application;
using ECom.ES.Infrastructure;
using ECom.ES.ReadModel;

var builder = WebApplication.CreateBuilder(args);

// DI registrations
builder.Services.AddSingleton<IEventStore, InMemoryEventStore>();
builder.Services.AddSingleton<IEventBus, SimpleEventBus>();
builder.Services.AddSingleton<IOrderReadModel, OrderSummaryProjection>(); // subscribes in ctor

builder.Services.AddTransient<CreateOrderHandler>();
builder.Services.AddTransient<AddItemHandler>();
builder.Services.AddTransient<PayOrderHandler>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();