using CoffeeShop.Core.Models;
using CoffeeShop.Core.Processors;
using CoffeeShop.Core.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CoffeeShop.Api.Services
{
    // Runs a background service to process pending orders
    public class OrderProcessingService : BackgroundService
    {
        private readonly ILogger<OrderProcessingService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        // Initializes service with logger and scope factory
        public OrderProcessingService(ILogger<OrderProcessingService> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        // Runs the service loop, processing orders every 5 seconds
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await ProcessOrdersAsync();
                await Task.Delay(5000, stoppingToken);
            }
        }

        // Processes all pending orders
        protected virtual async Task ProcessOrdersAsync()
        {
            // Creates a scope to resolve scoped services
            using (var scope = _scopeFactory.CreateScope())
            {
                var repository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
                var processor = scope.ServiceProvider.GetRequiredService<IOrderProcessor>();
                var pendingOrders = (await repository.GetAllOrdersAsync()).Where(o => o.Status == OrderStatus.Pending);

                // Processes each pending order
                foreach (var order in pendingOrders)
                {
                    // Sets order to in-progress
                    order.Status = OrderStatus.InProgress;
                    await repository.UpdateOrderAsync(order);

                    // Processes the order
                    await processor.ProcessOrderAsync(order);

                    // Updates the order status in the database
                    await repository.UpdateOrderAsync(order);
                }
            }
        }
    }
}