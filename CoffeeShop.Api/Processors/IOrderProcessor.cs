using CoffeeShop.Core.Models;
using System.Threading.Tasks;

namespace CoffeeShop.Core.Processors
{
    // Defines the contract for processing orders
    public interface IOrderProcessor
    {
        // Processes a single order asynchronously
        Task ProcessOrderAsync(Order order);
    }
}