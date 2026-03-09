using OrderService.Models;

namespace OrderService.Services;

public interface IOrderService
{
    IEnumerable<Order> GetAll();
    Order? GetById(Guid id);
    Order Create(string customerName, decimal totalAmount);
}
