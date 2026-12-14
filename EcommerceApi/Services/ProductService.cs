using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi;

public class ProductService
{
    private readonly EcommerceApiContext _context;

    public ProductService(EcommerceApiContext context)
    {
        _context = context;
    }

    public async Task<List<ProductDto>> GetProducts(int page, int pageSize, int? categoryId, ProductSort sort, bool descending)
    {
        var query = _context.Products.AsQueryable();
        query = query.Where(p => !p.Category!.IsDeleted);

        if(categoryId != null)
        {
            query = query
                .Where(p => p.CategoryId == categoryId);
        }

        Expression<Func<Product, object>> key = sort switch
        {
            ProductSort.Id => p => p.Id,
            ProductSort.Name => p => p.Name!,
            ProductSort.Price => p => p.Price,
            ProductSort.Stock => p => p.Stock,
            _ => p => p.Id
        };

        var sorted = descending ? query.OrderByDescending(key) : query.OrderBy(key);
        sorted = sorted.ThenBy(p => p.Id);

        var products = await sorted
        .Skip((page -1) * pageSize)
        .Take(pageSize)
        .Select(
            p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                CategoryId = p.CategoryId,
                Price = p.Price,
                Stock = p.Stock

            }
        ).ToListAsync();

        return products;
    }

    public async Task<ProductDto?> GetProduct(int id)
    {
        var product = await _context.Products
        .Where(p => p.Id == id)
        .Where(p => !p.Category!.IsDeleted)
        .Select(
            p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                CategoryId = p.CategoryId,
                Price = p.Price,
                Stock = p.Stock
            }
        ).FirstOrDefaultAsync();

        return product;
    }

    public async Task<ProductDto?> PostProduct(ProductDtoInput input)
    {
        if (!await CategoryExists(input.CategoryId))
            return null;

        Product product = new Product
        {
            Name = input.Name,
            CategoryId = input.CategoryId,
            Price = input.Price,
            Stock = input.Stock
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        ProductDto productDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            CategoryId = product.CategoryId,
            Price = product.Price,
            Stock = product.Stock
        };

        return productDto;
    }

    public async Task<bool> ChangeVisibility(int id, VisibilityInput input)
    {
        var product = await _context.Products
        .IgnoreQueryFilters()
        .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return false;

        product.IsDeleted = input.Hidden!.Value;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CategoryExists(int id)
    {
        return await _context.Categories.AnyAsync(c => c.Id == id);
    }
}