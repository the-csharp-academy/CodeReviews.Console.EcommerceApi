using System.Net.Http.Json;
using Spectre.Console;

namespace EcommerceConsole;

public static class ProductService
{
    private readonly static HttpClient client = ApiClient.client;

    public static async Task<int> GetProductsByCategory()
    {
        try
        {
            await CategoryService.GetCategories();

            int categoryId = AnsiConsole.Prompt(new TextPrompt<int>("Enter category to filter products for: (Enter 0 to finish)").DefaultValue(1));

            if(categoryId == 0)
            {
                return 0;
            }

            var response = await client.GetAsync($"api/products?page=1&pageSize=99&categoryId={categoryId}");

            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();

                if(products == null || products.Count == 0)
                {
                    Console.WriteLine("No products matching the search.");
                    return -1;
                }
                foreach(var product in products)
                {
                    PrintProduct(product);
                }

                return categoryId;
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to retrieve products. Status code: {response.StatusCode}. Details: {errorBody}");
                return -1;
            }
        }
        catch(Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
            return -1;
        }
    }

    public static async Task GetProducts()
    {
        try
        {
            int categoryId = 0;
            int page = AnsiConsole.Prompt(new TextPrompt<int>("Page:").DefaultValue(1));
            int pageSize = AnsiConsole.Prompt(new TextPrompt<int>("How many products per page?").DefaultValue(10));

            ProductOrderingOptions orderBy = AnsiConsole.Prompt(
                new SelectionPrompt<ProductOrderingOptions>()
                    .Title("Order by:")
                    .AddChoices(Enum.GetValues<ProductOrderingOptions>())
            );

            bool descending = AnsiConsole.Confirm("Descending order?", false);

            if(AnsiConsole.Confirm("Do you want to filter only a category?", false))
            {
                await CategoryService.GetCategories();
                categoryId = AnsiConsole.Ask<int>("Enter category ID to filter by:");
            }

            string url = $"api/products?page={page}&pageSize={pageSize}&sort={orderBy}&descending={descending}";
            if(categoryId != 0){
                url += $"&categoryId={categoryId}";
            }

            var response = await client.GetAsync(url);

            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
                
                if(products == null || products.Count == 0)
                {
                    Console.WriteLine("No products found.");
                    return;
                }
                foreach(var product in products)
                {
                    PrintProduct(product);
                }
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to retrieve products. Status code: {response.StatusCode}. Details: {errorBody}");
            }

        }catch(Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    public static async Task GetProduct()
    {
        int id = AnsiConsole.Ask<int>("Enter Id of the product to retrieve: ");
        try{
            var response = await client.GetAsync($"api/products/{id}");

            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var product = await response.Content.ReadFromJsonAsync<ProductDto>();

                if(product == null)
                {
                    Console.WriteLine("No product details found.");
                    return;
                }

                PrintProduct(product);
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to retrieve product. Status code: {response.StatusCode}. Details: {errorBody}");
            }
        }
        catch(Exception e){
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    public static async Task PostProduct()
    {
        await CategoryService.GetCategories();
        int category = AnsiConsole.Ask<int>("Select category ID for the new product: ");
        string name = AnsiConsole.Ask<string>("Enter product name: ");
        decimal price = AnsiConsole.Ask<decimal>("Enter product price: ");
        int stock = AnsiConsole.Ask<int>("Enter product stock: ");

        ProductDtoInput newProduct = new ProductDtoInput
        {
            Name = name,
            CategoryId = category,
            Price = price,
            Stock = stock
        };

        try
        {
            var response = await client.PostAsJsonAsync("api/products", newProduct);

            if(response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                var createdProduct = await response.Content.ReadFromJsonAsync<ProductDto>();

                if(createdProduct == null)
                {
                    Console.WriteLine("Product created but no details returned.");
                    return;
                }

                Console.WriteLine($"Product created successfully!");
                PrintProduct(createdProduct);
            }else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to create product. Status code: {response.StatusCode}. Details: {errorBody}");
            }
        }catch(Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    public static async Task HideShowProduct()
    {
        int id = AnsiConsole.Ask<int>("Insert the product ID to hide/show: ");
        bool hidden = AnsiConsole.Ask<bool>("Enter 'true' to hide or 'false' to show the product: ");

        if(!AnsiConsole.Confirm($"Are you sure you want to {(hidden ? "hide" : "show")} the product with Id {id}?", false))
        {
            Console.WriteLine("Operation cancelled.");
            return;
        }

        try{

            VisibilityInput visibilityInput = new VisibilityInput
            {
                Hidden = hidden
            };

            var response = await client.PatchAsJsonAsync($"api/Products/{id}", visibilityInput);

            if(response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Product with Id {id} has been {(hidden ? "hidden" : "shown")} successfully.");
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to update product visibility. Status code: {response.StatusCode}. Details: {errorBody}");
            }
        }catch(Exception e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    private static void PrintProduct(ProductDto dto)
    {
        Console.WriteLine($"Id: {dto.Id}, Name: {dto.Name}, CategoryId: {dto.CategoryId}, Price: {dto.Price:F2}, Stock: {dto.Stock}");
    }
}