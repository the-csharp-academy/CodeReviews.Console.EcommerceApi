using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly SaleService _service;

    public SalesController(SaleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<SaleDto>>> GetSales(
        [Range(1, int.MaxValue)] int page = 1,
        [Range(1, 100)] int pageSize = 10,
        SaleSort sort = SaleSort.Id,
        bool descending = false
    )
    {
        var sales = await _service.GetSales(page, pageSize, sort, descending);
        return sales;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SaleDto>> GetSale(int id)
    {
        var sale = await _service.GetSale(id);
        if(sale == null)
            return NotFound();

        return sale;
    }

    [HttpPost]
    public async Task<ActionResult<SaleDto>> PostSale(SaleDtoInput input)
    {
        (SaleDto? newSale, string? error) = await _service.PostSale(input);

        if(error != null)
            return BadRequest(error);

        return CreatedAtAction(nameof(GetSale), new{id = newSale!.Id}, newSale);
    }
}