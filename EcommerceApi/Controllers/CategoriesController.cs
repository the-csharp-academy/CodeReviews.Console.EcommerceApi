using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _service;

    public CategoriesController(CategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
    {
        var categories = await _service.CategoriesList();
        return categories;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDto>> GetCategory(int id)
    {
        var category = await _service.GetCategory(id);
        if(category == null)
            return NotFound();
        
        return category;
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> PostCategory(CategoryDtoInput input)
    {
        var categoryDto = await _service.PostCategory(input);
        return CreatedAtAction(nameof(GetCategory), new {id = categoryDto.Id}, categoryDto);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> ChangeVisibility(int id, VisibilityInput input)
    {
        bool changed = await _service.ChangeVisibility(id, input); 

        if(changed == false)
            return NotFound();
        
        return NoContent();
    }
}