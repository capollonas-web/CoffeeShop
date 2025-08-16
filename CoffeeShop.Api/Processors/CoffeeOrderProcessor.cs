using CoffeeShop.Core.Models;
using CoffeeShop.Core.Processors;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace CoffeeShop.Api.Processors
{
    // Processes coffee orders with retry logic
    public class CoffeeOrderProcessor : IOrderProcessor
    {
        private readonly ILogger<CoffeeOrderProcessor> _logger;
        private readonly Random _random = new();

        // Initializes processor with logger dependency
        public CoffeeOrderProcessor(ILogger<CoffeeOrderProcessor> logger)
        {
            _logger = logger;
        }

        // Processes an order, retrying up to 3 times if it fails
        public async Task ProcessOrderAsync(Order order)
        {
            bool success = false;
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    // Simulates coffee preparation (3 seconds)
                    await Task.Delay(3000);

                    // Simulates random failure (10% chance)
                    if (_random.NextDouble() < 0.1)
                        throw new Exception("Simulated preparation failure.");

                    // Marks order as ready on success
                    order.Status = OrderStatus.Ready;
                    order.CompletedAt = DateTime.UtcNow;
                    success = true;
                    _logger.LogInformation("Order {OrderId} completed successfully.", order.Id);
                    break;
                }
                catch (Exception ex)
                {
                    // Increments retry count and logs failure
                    order.RetryCount++;
                    _logger.LogWarning("Attempt {Attempt} failed for order {OrderId}: {Message}", attempt, order.Id, ex.Message);
                    if (order.RetryCount >= 3)
                    {
                        // Marks order as failed after 3 attempts
                        order.Status = OrderStatus.Failed;
                        _logger.LogError("Order {OrderId} failed after 3 attempts: {Message}", order.Id, ex.Message);
                        break;
                    }
                }
            }

            // Sets order to pending if not successful or failed
            if (!success && order.Status != OrderStatus.Failed)
            {
                order.Status = OrderStatus.Pending;
            }
        }
    }
}