using System.Net.Http.Json;
using Spectre.Console;

namespace EcommerceConsole;

public static class CategoryService
{
    private readonly static HttpClient client = ApiClient.client;

    public static async Task GetCategories()
    {
        try
        {
            var categories = await client.GetFromJsonAsync<List<CategoryDto>>("api/categories");

            if(categories == null || categories.Count == 0)
            {
                Console.WriteLine("No categories found.");
                return;
            }

            foreach (var category in categories)
            {
                Console.WriteLine($"Id: {category.Id}, Name: {category.Name}");
            }
        }catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

        public static async Task GetCategory()
    {
        int id = AnsiConsole.Ask<int>("Enter Id of the category to retrieve: ");
        try{
            var response = await client.GetAsync($"api/categories/{id}");

            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var category = await response.Content.ReadFromJsonAsync<CategoryDto>();

                if(category == null)
                {
                    Console.WriteLine("No category details found.");
                    return;
                }

                Console.WriteLine($"Id: {category.Id}, Name: {category.Name}");

            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to retrieve category. Status code: {response.StatusCode}. Details: {errorBody}");
            }
        }
        catch(Exception e){
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    public static async Task CreateCategory()
    {
        Console.WriteLine("Enter new category name: ");
        var name = Console.ReadLine();

        CategoryDtoInput newCategory = new CategoryDtoInput
        {
            Name = name
        };

        try
        {
            var response = await client.PostAsJsonAsync("api/categories", newCategory);

            if(response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                Console.WriteLine("Category created successfully.");
                CategoryDto? newCategoryCreated = await response.Content.ReadFromJsonAsync<CategoryDto>();
                if(newCategoryCreated != null)
                {
                    Console.WriteLine($"Id: {newCategoryCreated.Id}, Name: {newCategoryCreated.Name}");
                }
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to create category. Status code: {response.StatusCode}. Details: {errorBody}");
            }
        }catch (Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    public static async Task HideShowCategory()
    {
        await GetCategories();
        Console.WriteLine("");

        int id = AnsiConsole.Ask<int>("Enter the category ID to hide/show: ");
        bool hidden = AnsiConsole.Ask<bool>("Enter 'true' to hide or 'false' to show the category: ");

        if(!AnsiConsole.Confirm($"Are you sure you want to {(hidden ? "hide" : "show")} category with ID {id}?", false))
        {
            Console.WriteLine("Operation cancelled.");
            return;
        }

        try
        {
            VisibilityInput visibilityInput = new VisibilityInput
            {
                Hidden = hidden
            };

            var response = await client.PatchAsJsonAsync($"api/categories/{id}", visibilityInput);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Category with id {id} is now {(hidden ? "hidden" : "visible")}.");
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to edit category visibility. Status code: {response.StatusCode}. Details: {errorBody}");
            }
        }catch(Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }
}