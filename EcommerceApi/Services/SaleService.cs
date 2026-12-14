using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi;

public class SaleService
{
    private readonly EcommerceApiContext _context;

    public SaleService(EcommerceApiContext context)
    {
        _context = context;
    }

    public async Task<List<SaleDto>> GetSales(int page, int pageSize, SaleSort sort, bool descending)
    {
        var query = _context.Sales.AsQueryable();

        Expression<Func<Sale, object>> key = sort switch
        {
            SaleSort.Id => s => s.Id,
            SaleSort.Date => s => s.Date,
            SaleSort.LineCount => s => s.SaleItems.Count(),
            SaleSort.TotalQuantity => s => s.SaleItems.Sum(i => i.Quantity),
            _ => s => s.Id
        };

        var sorted = descending ? query.OrderByDescending(key) : query.OrderBy(key);
        sorted = sorted.ThenBy(s => s.Id);

        var sales = await sorted
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(
            s => new SaleDto
            {
                Id = s.Id,
                Date = s.Date,
                Items = s.SaleItems
                .Select(
                    si => new SaleItemDto
                    {
                        ProductId = si.ProductId,
                        Quantity = si.Quantity,
                        UnitPrice = si.UnitPrice
                    }
                ).ToList()
            }
        ).ToListAsync();

        foreach(var sale in sales)
        {
            sale.Total = Math.Round(sale.Items.Sum(
                    si => si.Quantity * si.UnitPrice
            ), 2);
        }
        
        return sales;
    }

    public async Task<SaleDto?> GetSale(int id)
    {
        var sale = await _context.Sales
        .Where(s => s.Id == id)
        .Select(
            s => new SaleDto
            {
                Id = s.Id,
                Date = s.Date,
                Items = s.SaleItems
                .Select(
                    si => new SaleItemDto
                    {
                        ProductId = si.ProductId,
                        Quantity = si.Quantity,
                        UnitPrice = si.UnitPrice
                    }
                ).ToList()
            }
        ).FirstOrDefaultAsync();

        if(sale == null)
            return null;

        sale.Total = Math.Round(sale.Items.Sum(
            si => si.Quantity * si.UnitPrice
        ), 2);

        return sale;
    }

    public async Task<(SaleDto? Sale, string? Error)> PostSale(SaleDtoInput input)
    {

        var productIds = input.Items.Select(i => i.ProductId).ToList();

        var products = await _context.Products
        .Where(p => productIds.Contains(p.Id))
        .Where(p => !p.Category!.IsDeleted)
        .ToListAsync();

        foreach (var item in input.Items)
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId);

            if (product == null)
            {
                return (null, $"Product {item.ProductId} does not exist.");
            }

            var quantityRequested = input.Items
            .Where(i => i.ProductId == item.ProductId)
            .Sum(i => i.Quantity);
            
            if (product.Stock < quantityRequested)
            {
                return (null, $"Insufficient stock for product {item.ProductId}.");
            }
        }

        Sale sale = new Sale
        {
            Date = DateTime.UtcNow

        };

        foreach (var item in input.Items)
        {
            var product = products.FirstOrDefault(p => p.Id == item.ProductId);

            product!.Stock -= item.Quantity;

            SaleItem saleItem = new SaleItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
            };

            sale.SaleItems.Add(saleItem);
        }

        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        SaleDto saleDto = new SaleDto
        {
            Id = sale.Id,
            Date = sale.Date,
            Items = sale.SaleItems
            .Select(
                si => new SaleItemDto
                {
                    ProductId = si.ProductId,
                    Quantity = si.Quantity,
                    UnitPrice = si.UnitPrice
                }
            ).ToList(),
            Total = Math.Round(sale.SaleItems.Sum(
                si => si.Quantity * si.UnitPrice
            ), 2)
        };

        return (saleDto, null);
    }
}