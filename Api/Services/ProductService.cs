using Api.Data;
using Api.Dtos;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Services;

public class ProductService(AppDbContext db) : IProductService
{
    public Task<List<Product>> GetAllAsync() => db.Products.ToListAsync();
    public async Task<Product?> GetByIdAsync(int id) => await db.Products.FindAsync(id);
    public async Task<Product> CreateAsync(ProductRequest request)
    {
        var product = new Product { Name = request.Name, Price = request.Price };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }
    public async Task<Product?> UpdateAsync(int id, ProductRequest request)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return null;

        product.Name = request.Name;
        product.Price = request.Price;

        await db.SaveChangesAsync();
        return product;
    }
    public async Task<DeleteProductResult> DeleteAsync(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return DeleteProductResult.NotFound;

        // FK is Restrict: a product with orders cannot be deleted, report it instead of a 500
        if (await db.Orders.AnyAsync(o => o.ProductId == id)) return DeleteProductResult.HasOrders;

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return DeleteProductResult.Deleted;
    }
}