using System.ComponentModel.DataAnnotations;

namespace EcommerceApi;

public class SaleItemDtoInput
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set;}
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}