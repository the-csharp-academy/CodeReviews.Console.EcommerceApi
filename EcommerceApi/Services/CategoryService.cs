using Microsoft.EntityFrameworkCore;

namespace EcommerceApi;

public class CategoryService
{
    private readonly EcommerceApiContext _context;

    public CategoryService(EcommerceApiContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDto>> CategoriesList()
    {
        var categories = await _context.Categories
            .Select(
                c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                }
            )
            .ToListAsync();
        return categories;
    }

    public async Task<CategoryDto?> GetCategory(int id)
    {
        var category = await _context.Categories
        .Where(c => c.Id == id)
        .Select(
            c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name
            }
        )
        .FirstOrDefaultAsync();

        return category;
    }

    public async Task<CategoryDto> PostCategory(CategoryDtoInput input)
    {
        Category category = new Category
        {
            Name = input.Name
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        CategoryDto categoryDto = new CategoryDto
        {
            Name = category.Name,
            Id = category.Id
        };

        return categoryDto;
    }

    public async Task<bool> ChangeVisibility(int id, VisibilityInput input)
    {
        var category = await _context.Categories
        .IgnoreQueryFilters()
        .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
            return false;

        category.IsDeleted = input.Hidden!.Value;

        await _context.SaveChangesAsync(); 
        
        return true;
    }
}