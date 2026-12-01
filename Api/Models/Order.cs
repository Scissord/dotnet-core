namespace Api.Models;

public enum OrderStatus
{
    Pending,
    Paid,
    Failed,
    Refunded
}

public class Order
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    // Price snapshot: the product price may change, the order must not
    public decimal Amount { get; set; }

    public string Currency { get; set; } = "usd";

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public string? StripeSessionId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
