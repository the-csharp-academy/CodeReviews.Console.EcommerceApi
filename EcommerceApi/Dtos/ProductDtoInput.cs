using System.ComponentModel.DataAnnotations;

namespace EcommerceApi;

public class ProductDtoInput
{
    [Required]
    [StringLength(100)]
    public string? Name { get; set; }
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal Price { get; set; }
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}