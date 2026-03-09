using OrderService.Models;
using SharedKernel.Logging;

namespace OrderService.Services;

public class OrderManager : IOrderService
{
    private readonly List<Order> _orders = new();
    private readonly IAppLogger _logger;

    public OrderManager(IAppLogger logger)
    {
        _logger = logger;
    }

    public IEnumerable<Order> GetAll()
    {
        _logger.Debug("GetAll ise dusdu.");
        return _orders;
    }

    public Order? GetById(Guid id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);

        if (order is null)
            _logger.Warning($"sifaris tapilmadi: {id}");
        else
            _logger.Debug($"sifaris tapild: {id}");

        return order;
    }

    public Order Create(string customerName, decimal totalAmount)
    {
        var order = new Order(Guid.NewGuid(), customerName, totalAmount, DateTime.UtcNow);
        _orders.Add(order);
        _logger.Info($"yeni sifaris yaradildi → Id: {order.Id}, user: {customerName}, total: {totalAmount:C}");
        return order;
    }
}
