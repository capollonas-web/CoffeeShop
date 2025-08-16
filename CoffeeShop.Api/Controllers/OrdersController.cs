using CoffeeShop.Core.Models;
using CoffeeShop.Core.Repositories;
using CoffeeShop.Core.Validators;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CoffeeShop.Api.Controllers
{   // Handles HTTP requests for order-related operations
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderValidator _orderValidator;
        
        // Initializes controller with repository and validator dependencies
        public OrdersController(IOrderRepository orderRepository, IOrderValidator orderValidator)
        {
            _orderRepository = orderRepository;
            _orderValidator = orderValidator;
        }

        //Creates a new order from the provided payload
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(CoffeeOrderPayload payload)
        {
            // Validates the order payload
            if (!_orderValidator.IsValid(payload))
            {
                return BadRequest("Invalid order payload.");
            }

            // Creates a new order with pending status
            var order = new Order
            {
                Id = Guid.NewGuid(),
                PayloadJson = JsonSerializer.Serialize(payload),
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                RetryCount = 0
            };

            // Saves the order to the database
            await _orderRepository.AddOrderAsync(order);
            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }
        
        // Retrieves all orders from the database
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            var orders = await _orderRepository.GetAllOrdersAsync();
            return Ok(orders);
        }

        // Retrieves a specific order by its ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(Guid id)
        {
            var order = await _orderRepository.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }
    }
}