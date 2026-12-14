namespace EcommerceConsole;

public class SaleDto
{
    public int Id { get; set; }
    public DateTime Date { get; set;}
    public List<SaleItemDto> Items { get; set; } = [];
    public decimal Total { get; set; }
}