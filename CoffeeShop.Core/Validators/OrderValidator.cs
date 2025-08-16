using CoffeeShop.Core.Models;

namespace CoffeeShop.Core.Validators
{
    // Validates coffee order payloads
    public class OrderValidator : IOrderValidator
    {
        // Checks if the payload meets valid criteria
        public bool IsValid(CoffeeOrderPayload payload)
        {
            // Returns false if payload is null
            if (payload == null)
                return false;

            // Defines valid options for order fields
            var validSizes = new[] { "Small", "Medium", "Large" };
            var validCoffeeTypes = new[] { "Latte", "Espresso", "Cappuccino" };
            var validMilkTypes = new[] { "Whole", "Skim", "Oat", "Almond", "Soy", "None" };
            var validTemperatures = new[] { "Hot", "Iced" };

            // Validates size, coffee type, milk type, sugar count, and temperature
            return validSizes.Contains(payload.Size)
                && validCoffeeTypes.Contains(payload.CoffeeType)
                && validMilkTypes.Contains(payload.MilkType)
                && payload.SugarCount >= 0
                && validTemperatures.Contains(payload.Temperature);
        }
    }
}