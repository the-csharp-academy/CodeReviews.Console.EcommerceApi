using Microsoft.EntityFrameworkCore;

namespace EcommerceApi;

public class SaleItem
{
    public int Id { get; set; }
    public int SaleId { get; set;}
    public Sale? Sale { get; set;}
    public int ProductId { get; set;}
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }
}