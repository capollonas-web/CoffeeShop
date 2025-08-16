using CoffeeShop.Core.Models;
using CoffeeShop.Core.Repositories;
using CoffeeShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoffeeShop.Infrastructure.Repositories
{
    // Manages order data operations with the database
    public class OrderRepository : IOrderRepository
    {
        private readonly CoffeeShopDbContext _context;

        // Initializes repository with database context
        public OrderRepository(CoffeeShopDbContext context)
        {
            _context = context;
        }

        // Adds a new order to the database
        public async Task AddOrderAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
        }
        
        // Retrieves all orders from the database
        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders.ToListAsync();
        }

        // Retrieves an order by its ID
        public async Task<Order?> GetOrderByIdAsync(Guid id)
        {
            return await _context.Orders.FindAsync(id);
        }

        // Updates an existing order in the database
        public async Task UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }
    }
}