namespace EcommerceApi;

public class Category
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public List<Product> Products { get; set; } = [];
    public bool IsDeleted { get; set; }
}