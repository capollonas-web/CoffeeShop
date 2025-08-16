using CoffeeShop.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Infrastructure.Data
{
    // Manages database access for the coffee shop application
    public class CoffeeShopDbContext : DbContext
    {
        // Represents the Orders table in the database
        public DbSet<Order> Orders { get; set; }

        // Initializes the context with database options
        public CoffeeShopDbContext(DbContextOptions<CoffeeShopDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .Property(o => o.Status)
                .HasConversion<string>();
        }
    }
}