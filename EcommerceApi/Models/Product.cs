using Microsoft.EntityFrameworkCore;

namespace EcommerceApi;

public class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    [Precision(18, 2)]
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public List<SaleItem> SaleItems { get; set; } = [];
    public bool IsDeleted { get; set; }
}