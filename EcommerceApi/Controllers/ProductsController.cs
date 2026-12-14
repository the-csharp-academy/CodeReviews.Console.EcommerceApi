using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _service;

    public ProductsController(ProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetProducts(
        [Range(1, int.MaxValue)]int page = 1, 
        [Range(1, 100)]int pageSize = 10,
        int? categoryId = null,
        ProductSort sort = ProductSort.Id,
        bool descending = false

    )
    {
        var products = await _service.GetProducts(page, pageSize, categoryId, sort, descending);
        return products;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _service.GetProduct(id);
        if(product == null)
            return NotFound();

        return product;
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> PostProduct(ProductDtoInput input)
    {
        var product = await _service.PostProduct(input);
        if(product == null)
            return BadRequest("Category does not exist.");

        return CreatedAtAction(nameof(GetProduct), new{id = product.Id}, product);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> ChangeVisibility(int id, VisibilityInput input)
    {
        bool changed = await _service.ChangeVisibility(id, input);

        if(!changed)
            return NotFound();

        return NoContent(); 
    }
}