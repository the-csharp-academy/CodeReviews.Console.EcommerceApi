using System.ComponentModel.DataAnnotations;

namespace EcommerceApi;

public class SaleDtoInput
{
    [Required][MinLength(1)]
    public List<SaleItemDtoInput> Items { get; set; } = [];
}