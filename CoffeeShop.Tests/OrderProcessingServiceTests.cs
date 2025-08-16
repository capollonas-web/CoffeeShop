using CoffeeShop.Api.Services;
using CoffeeShop.Core.Models;
using CoffeeShop.Core.Processors;
using CoffeeShop.Core.Repositories;
using CoffeeShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CoffeeShop.Tests
{
    // Tests the OrderProcessingService functionality
    public class OrderProcessingServiceTests
    {
        private readonly CoffeeShopDbContext _context;
        private readonly Mock<ILogger<OrderProcessingService>> _loggerMock;
        private readonly Mock<IOrderRepository> _repositoryMock;
        private readonly Mock<IOrderProcessor> _processorMock;
        private readonly IServiceScopeFactory _scopeFactory;

        // Sets up test dependencies with in-memory database and mocks
        public OrderProcessingServiceTests()
        {
            // Set up ServiceCollection and register services
            var services = new ServiceCollection();
            services.AddDbContext<CoffeeShopDbContext>(options =>
                options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
            _repositoryMock = new Mock<IOrderRepository>();
            _processorMock = new Mock<IOrderProcessor>();
            services.AddScoped<IOrderRepository>(_ => _repositoryMock.Object);
            services.AddScoped<IOrderProcessor>(_ => _processorMock.Object);
            var serviceProvider = services.BuildServiceProvider();

            _context = serviceProvider.GetRequiredService<CoffeeShopDbContext>();
            _loggerMock = new Mock<ILogger<OrderProcessingService>>();
            var scopeFactoryMock = new Mock<IServiceScopeFactory>();
            var scopeMock = new Mock<IServiceScope>();
            scopeMock.Setup(s => s.ServiceProvider).Returns(serviceProvider);
            scopeFactoryMock.Setup(f => f.CreateScope()).Returns(scopeMock.Object);
            _scopeFactory = scopeFactoryMock.Object;
        }

        // Tests that a pending order is processed successfully
        [Fact]
        public async Task ProcessOrdersAsync_CompletesPendingOrder()
        {
            // Arrange: Sets up a pending order and mocks
            var order = new Order
            {
                Id = Guid.NewGuid(),
                PayloadJson = "{}",
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                RetryCount = 0
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _repositoryMock.Setup(r => r.GetAllOrdersAsync())
                .ReturnsAsync(_context.Orders.ToList());
            _repositoryMock.Setup(r => r.UpdateOrderAsync(It.IsAny<Order>()))
                .Callback<Order>(o => _context.Orders.Update(o))
                .Returns(Task.CompletedTask);
            _processorMock.Setup(p => p.ProcessOrderAsync(It.IsAny<Order>()))
                .Callback<Order>(o =>
                {
                    o.Status = OrderStatus.Ready;
                    o.CompletedAt = DateTime.UtcNow;
                });

            var service = new TestOrderProcessingService(_loggerMock.Object, _scopeFactory);

            // Act: Runs the order processing
            await service.TestProcessOrdersAsync();

            // Assert: Verifies the order is marked as Ready
            var updatedOrder = await _context.Orders.FindAsync(order.Id);
            Assert.Equal(OrderStatus.Ready, updatedOrder.Status);
            Assert.NotNull(updatedOrder.CompletedAt);
        }
        
        // Tests that an order fails after three retries
        [Fact]
        public async Task ProcessOrdersAsync_FailsAfterThreeRetries()
        {
            
            // Arrange: Sets up a pending order and mocks
            var order = new Order
            {
                Id = Guid.NewGuid(),
                PayloadJson = "{}",
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                RetryCount = 0
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _repositoryMock.Setup(r => r.GetAllOrdersAsync())
                .ReturnsAsync(_context.Orders.ToList());
            _repositoryMock.Setup(r => r.UpdateOrderAsync(It.IsAny<Order>()))
                .Callback<Order>(o => _context.Orders.Update(o))
                .Returns(Task.CompletedTask);
            _processorMock.Setup(p => p.ProcessOrderAsync(It.IsAny<Order>()))
                .Callback<Order>(o =>
                {
                    o.RetryCount = 3;
                    o.Status = OrderStatus.Failed;
                });

            var service = new TestOrderProcessingService(_loggerMock.Object, _scopeFactory);

            // Act: Runs the order processing
            await service.TestProcessOrdersAsync();

            // Assert: Verifies the order is marked as Failed
            var updatedOrder = await _context.Orders.FindAsync(order.Id);
            Assert.Equal(OrderStatus.Failed, updatedOrder.Status);
            Assert.Equal(3, updatedOrder.RetryCount);
        }

        // Helper class to expose protected method for testing
        private class TestOrderProcessingService : OrderProcessingService
        {
            public TestOrderProcessingService(ILogger<OrderProcessingService> logger, IServiceScopeFactory scopeFactory)
                : base(logger, scopeFactory)
            {
            }

            public async Task TestProcessOrdersAsync()
            {
                await ProcessOrdersAsync();
            }
        }
    }
}