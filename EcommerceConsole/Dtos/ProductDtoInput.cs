namespace EcommerceConsole;

public class ProductDtoInput
{
    public string? Name { get; set; }
    public int CategoryId { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}