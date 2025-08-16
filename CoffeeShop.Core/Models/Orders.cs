namespace CoffeeShop.Core.Models
{
    // Represents an order in the database
    public class Order
    {
        public Guid Id { get; set; } // Unique identifier for the order
        public string PayloadJson { get; set; } = string.Empty; // JSON string of the order payload
        public OrderStatus Status { get; set; } // Current status (Pending, InProgress, Ready, Failed)
        public int RetryCount { get; set; } // When the order was created
        public DateTime CreatedAt { get; set; } // When the order was completed (null if not completed)
        public DateTime? CompletedAt { get; set; } // Number of retry attempts
    }

    // Defines possible order statuses
    public enum OrderStatus
    {
        Pending,
        InProgress,
        Ready,
        Failed
    }
}