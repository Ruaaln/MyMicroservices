namespace OrderService.Models;

public record Order(
    Guid Id,
    string CustomerName,
    decimal TotalAmount,
    DateTime CreatedAt
);
