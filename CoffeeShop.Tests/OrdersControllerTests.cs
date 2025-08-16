using CoffeeShop.Api.Controllers;
using CoffeeShop.Core.Models;
using CoffeeShop.Core.Repositories;
using CoffeeShop.Core.Validators;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Text.Json;
using Xunit;

namespace CoffeeShop.Tests
{
    // Tests the OrdersController API endpoints
    public class OrdersControllerTests
    {
        private readonly Mock<IOrderRepository> _mockRepository;
        private readonly Mock<IOrderValidator> _mockValidator;
        private readonly OrdersController _controller;

        // Sets up test dependencies with mocks
        public OrdersControllerTests()
        {
            _mockRepository = new Mock<IOrderRepository>();
            _mockValidator = new Mock<IOrderValidator>();
            _controller = new OrdersController(_mockRepository.Object, _mockValidator.Object);
        }

        // Tests creating an order with a valid payload
        [Fact]
        public async Task PostOrder_ValidPayload_ReturnsCreated()
        {
            // Arrange: Sets up a valid payload and mocks
            var payload = new CoffeeOrderPayload
            {
                Size = "Medium",
                CoffeeType = "Latte",
                MilkType = "Almond",
                SugarCount = 1,
                ExtraShot = true,
                Temperature = "Hot",
                Notes = "No foam"
            };
            _mockValidator.Setup(v => v.IsValid(payload)).Returns(true);
            _mockRepository.Setup(r => r.AddOrderAsync(It.IsAny<Order>())).Returns(Task.CompletedTask);

            // Act: Calls the POST endpoint
            var result = await _controller.PostOrder(payload);

            // Assert: Verifies the order is created
            var actionResult = Assert.IsType<ActionResult<Order>>(result);
            var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var order = Assert.IsType<Order>(createdResult.Value);
            Assert.Equal(OrderStatus.Pending, order.Status);
            Assert.Equal(0, order.RetryCount);
            Assert.NotNull(order.CreatedAt);
            Assert.Null(order.CompletedAt);
            Assert.Equal(JsonSerializer.Serialize(payload), order.PayloadJson);
        }

        // Tests creating an order with an invalid payload
        [Fact]
        public async Task PostOrder_InvalidPayload_ReturnsBadRequest()
        {
            // Arrange: Sets up an invalid payload
            var payload = new CoffeeOrderPayload
            {
                Size = "InvalidSize",
                CoffeeType = "Latte",
                MilkType = "Almond",
                SugarCount = 1,
                ExtraShot = true,
                Temperature = "Hot",
                Notes = "No foam, please"
            };
            _mockValidator.Setup(v => v.IsValid(payload)).Returns(false);

            // Act: Calls the POST endpoint
            var result = await _controller.PostOrder(payload);

            // Assert: Verifies a bad request response
            var actionResult = Assert.IsType<ActionResult<Order>>(result);
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
            Assert.Equal("Invalid order payload.", badRequestResult.Value);
        }

        // Tests retrieving all orders
        [Fact]
        public async Task GetOrders_ReturnsAllOrders()
        {
            // Arrange: Sets up mock orders
            var orders = new List<Order>
            {
                new Order { Id = Guid.NewGuid(), PayloadJson = "{}", Status = OrderStatus.Pending, CreatedAt = DateTime.UtcNow, RetryCount = 0 },
                new Order { Id = Guid.NewGuid(), PayloadJson = "{}", Status = OrderStatus.Ready, CreatedAt = DateTime.UtcNow, RetryCount = 0, CompletedAt = DateTime.UtcNow }
            };
            _mockRepository.Setup(r => r.GetAllOrdersAsync()).ReturnsAsync(orders);

            // Act: Calls the GET endpoint
            var result = await _controller.GetOrders();

            // Assert: Verifies all orders are returned
            var actionResult = Assert.IsType<ActionResult<IEnumerable<Order>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnedOrders = Assert.IsType<List<Order>>(okResult.Value);
            Assert.Equal(2, returnedOrders.Count);
            Assert.Contains(returnedOrders, o => o.Id == orders[0].Id);
            Assert.Contains(returnedOrders, o => o.Id == orders[1].Id);
        }

        // Tests retrieving an order by valid ID
        [Fact]
        public async Task GetOrder_ValidId_ReturnsOrder()
        {
            // Arrange: Sets up a mock order
            var orderId = Guid.NewGuid();
            var order = new Order
            {
                Id = orderId,
                PayloadJson = "{}",
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                RetryCount = 0
            };
            _mockRepository.Setup(r => r.GetOrderByIdAsync(orderId)).ReturnsAsync(order);

            // Act: Calls the GET by ID endpoint
            var result = await _controller.GetOrder(orderId);

            // Assert: Verifies the correct order is returned
            var actionResult = Assert.IsType<ActionResult<Order>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnedOrder = Assert.IsType<Order>(okResult.Value);
            Assert.Equal(orderId, returnedOrder.Id);
        }

        // Tests retrieving an order with an invalid ID
        [Fact]
        public async Task GetOrder_InvalidId_ReturnsNotFound()
        {
            // Arrange: Sets up an invalid ID
            var invalidId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetOrderByIdAsync(invalidId)).ReturnsAsync((Order?)null);

            // Act: Calls the GET by ID endpoint
            var result = await _controller.GetOrder(invalidId);

            // Assert: Verifies a not found response
            var actionResult = Assert.IsType<ActionResult<Order>>(result);
            Assert.IsType<NotFoundResult>(actionResult.Result);
        }
    }
}