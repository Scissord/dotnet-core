using Api.Dtos;
using Api.Models;

namespace Api.Services;

public interface IOrderService
{
    // null when the product does not exist
    Task<CreateOrderResponse?> CreateAsync(CreateOrderRequest request, CancellationToken ct);
    Task<Order?> GetByIdAsync(int id, CancellationToken ct);
}
