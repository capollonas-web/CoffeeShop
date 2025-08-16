using CoffeeShop.Core.Models;

namespace CoffeeShop.Core.Validators
{
    // Defines the contract for validating coffee order payloads
    public interface IOrderValidator
    {
        // Checks if an order payload is valid
        bool IsValid(CoffeeOrderPayload payload);
    }
}