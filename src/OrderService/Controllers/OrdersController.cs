using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;
using SharedKernel.Logging;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IAppLogger _logger;

    public OrdersController(IOrderService orderService, IAppLogger logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Order>> GetAll()
    {
        _logger.Info("GET /api/orders isdegi alındı.");
        return Ok(_orderService.GetAll());
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Order> GetById(Guid id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
        {
            _logger.Warning($"bu id de order tapilmadi..");
            return NotFound();
        }
        return Ok(order);
    }

    [HttpPost]
    public ActionResult<Order> Create([FromBody] CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName) || request.TotalAmount <= 0)
        {
            _logger.Warning("uguruszsirgu.");
            return BadRequest("Musteri adı ve 0 dan boyuk deyerdaxil edin.");
        }

        var order = _orderService.Create(request.CustomerName, request.TotalAmount);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }
}

public record CreateOrderRequest(string CustomerName, decimal TotalAmount);
