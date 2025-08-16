namespace CoffeeShop.Core.Models
{
    // Represents the data structure for a coffee order request
    public class CoffeeOrderPayload
    {
        public string Size { get; set; } = string.Empty;
        public string CoffeeType { get; set; } = string.Empty;
        public string MilkType { get; set; } = string.Empty;
        public int SugarCount { get; set; }
        public bool ExtraShot { get; set; }
        public string Temperature { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}