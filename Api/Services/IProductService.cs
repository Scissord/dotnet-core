using Api.Dtos;
using Api.Models;

namespace Api.Services;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(ProductRequest request);
    Task<Product?> UpdateAsync(int id, ProductRequest request);
    Task<DeleteProductResult> DeleteAsync(int id);
}

public enum DeleteProductResult
{
    Deleted,
    NotFound,
    HasOrders
}

