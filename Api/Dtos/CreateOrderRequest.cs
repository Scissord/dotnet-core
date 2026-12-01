using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

// Only the product id: the amount is never taken from the client, it is read from the database
public class CreateOrderRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }
}
