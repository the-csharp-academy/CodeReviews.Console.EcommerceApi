using System.ComponentModel.DataAnnotations;

namespace EcommerceApi;

public class CategoryDtoInput
{
    [Required]
    [StringLength(100)]
    public string? Name { get; set; }
}