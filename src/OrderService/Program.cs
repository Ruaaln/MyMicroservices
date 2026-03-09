using OrderService.Services;
using SharedKernel.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAppLogging("OrderService");

builder.Services.AddSingleton<IOrderService, OrderManager>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
