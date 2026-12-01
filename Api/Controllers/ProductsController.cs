using Api.Dtos;
using Api.Models;
using Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("products")]
public class ProductController(IProductService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll() => await service.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await service.GetByIdAsync(id);
        if (product is null) return NotFound();
        return product;
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create(ProductRequest request)
    {
        var product = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Product>> Update(int id, ProductRequest request)
    {
        var product = await service.UpdateAsync(id, request);
        if (product is null) return NotFound();
        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await service.DeleteAsync(id) switch
        {
            DeleteProductResult.NotFound => NotFound(),
            DeleteProductResult.HasOrders => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Product has orders",
                detail: "A product that has orders cannot be deleted."),
            _ => NoContent()
        };
    }
}
