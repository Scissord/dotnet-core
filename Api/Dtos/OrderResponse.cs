using Api.Models;

namespace Api.Dtos;

public record OrderResponse(
    int Id,
    int ProductId,
    decimal Amount,
    string Currency,
    OrderStatus Status,
    DateTime CreatedAt)
{
    public static OrderResponse From(Order order) => new(
        order.Id, order.ProductId, order.Amount, order.Currency, order.Status, order.CreatedAt);
}

public record CreateOrderResponse(OrderResponse Order, string CheckoutUrl);
