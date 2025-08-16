using CoffeeShop.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoffeeShop.Core.Repositories
{
    // Defines the contract for accessing and managing order data
    public interface IOrderRepository
    {
        // Adds a new order to the database
        Task AddOrderAsync(Order order);

        // Retrieves all orders from the database
        Task<IEnumerable<Order>> GetAllOrdersAsync();

        // Retrieves a specific order by its ID
        Task<Order> GetOrderByIdAsync(Guid id);

        // Updates an existing order in the database
        Task UpdateOrderAsync(Order order);
    }
}