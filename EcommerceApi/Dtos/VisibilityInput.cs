using System.ComponentModel.DataAnnotations;

namespace EcommerceApi;

public class VisibilityInput
{
    [Required]
    public bool? Hidden { get; set; }    
}