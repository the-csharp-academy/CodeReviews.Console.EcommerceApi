namespace EcommerceApi;

public class Sale
{
    public int Id { get; set; }
    public DateTime Date { get; set;}
    public List<SaleItem> SaleItems { get; set; } = [];
    public bool IsDeleted { get; set; }
}