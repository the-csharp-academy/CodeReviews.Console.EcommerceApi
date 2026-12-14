using System.Net.Http.Json;
using Spectre.Console;

namespace EcommerceConsole;

public static class SaleService
{
    private readonly static HttpClient client = ApiClient.client;

    public static async Task GetSales()
    {
        int page = AnsiConsole.Prompt(new TextPrompt<int>("Page:").DefaultValue(1));
        int pageSize = AnsiConsole.Prompt(new TextPrompt<int>("How many sales per page?").DefaultValue(10));

        SaleOrderingOptions orderBy = AnsiConsole.Prompt(
            new SelectionPrompt<SaleOrderingOptions>()
                .Title("Order by:")
                .AddChoices(Enum.GetValues<SaleOrderingOptions>())
        );

        bool descending = AnsiConsole.Confirm("Descending order?", false);

        string url = $"api/sales?page={page}&pageSize={pageSize}&sort={orderBy}&descending={descending}";

        try
        {
            var response = await client.GetAsync(url);

            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var sales = await response.Content.ReadFromJsonAsync<List<SaleDto>>();

                if(sales == null || sales.Count == 0)
                {
                    Console.WriteLine("No sales found.");
                    return;
                }
                foreach(var sale in sales)
                {
                    PrintSale(sale);
                }
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to retrieve sales. Status code: {response.StatusCode}. Details: {errorBody}");
            }
        }catch(Exception e)
        {
            Console.WriteLine($"An error occurred while retrieving sales: {e.Message}");
        }
    }

    public static async Task GetSale()
    {
        int id = AnsiConsole.Prompt(new TextPrompt<int>("Sale Id:").DefaultValue(1));
        try{
            var response = await client.GetAsync($"api/sales/{id}");

            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var sale = await response.Content.ReadFromJsonAsync<SaleDto>();

                if(sale == null)
                {
                    Console.WriteLine("No sale details found.");
                    return;
                }
                PrintSale(sale);
            }
            else
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to retrieve sale. Status code: {response.StatusCode}. Details: {errorBody}");
            }
        }catch(Exception e)
        {
            Console.WriteLine($"An error occurred while retrieving the sale: {e.Message}");
        }
    }

    public static async Task PostSale()
    {
        Console.Clear();
        bool keepShopping = true;
        List<SaleItemDtoInput> items = new List<SaleItemDtoInput>();

        do
        {
            Console.Clear();
            int categoryId = await ProductService.GetProductsByCategory();

            if(categoryId == 0)
            {
                break;
            }
            if(categoryId == -1)
            {
                Menu.WaitForKey();
                continue;
            }

            int id = AnsiConsole.Prompt(new TextPrompt<int>("What item do you want to purchase? (0 to go back)").DefaultValue(0));

            if(id == 0)
            {
                continue;
            }

            try
            {
                var response = await client.GetAsync($"api/products/{id}");

                if(response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var product = await response.Content.ReadFromJsonAsync<ProductDto>();

                    if(product == null)
                    {
                        Console.WriteLine("No product details found, closing sale.");
                        break;
                    }

                    var quantity = AnsiConsole.Prompt(new TextPrompt<int>($"How many {product.Name} do you want to buy?")
                        .DefaultValue(1)
                        .Validate(q => q > 0 ? ValidationResult.Success() : ValidationResult.Error("The quantity must be at least 1")));

                    if(quantity > product.Stock)
                    {
                        Console.WriteLine("Not enough stock for the product.");
                    }
                    else
                    {
                        items.Add(new SaleItemDtoInput{ProductId = id, Quantity = quantity});
                    }
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Failed to retrieve product. Status code: {response.StatusCode}. Details: {errorBody}");
                }
            }
            catch(Exception e)
            {
                Console.WriteLine($"An error occurred while retrieving the product: {e.Message}");
            }
            
            keepShopping = AnsiConsole.Confirm("Do you want to keep shopping?");

        }while(keepShopping);

        SaleDtoInput sale = new SaleDtoInput { Items = items};

        if(sale.Items.Count == 0)
        {
            Console.WriteLine("You need at least 1 item to create a sale");
            return;
        }

        try
        {
            var finalResponse = await client.PostAsJsonAsync("api/sales", sale);

            if(finalResponse.StatusCode == System.Net.HttpStatusCode.Created)
            {
                var finalSale = await finalResponse.Content.ReadFromJsonAsync<SaleDto>();

                if(finalSale == null)
                {
                    Console.WriteLine("Sale created but no details returned.");
                    return;
                }
                Console.WriteLine("Sale created successfully!");
                PrintSale(finalSale);
            }
            else
            {
                var errorBody = await finalResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to create sale. Status code: {finalResponse.StatusCode}. Details: {errorBody}");
            }
        }catch(Exception e)
        {
            Console.WriteLine($"An error occurred while creating the sale: {e.Message}"); 
        }
    }

    private static void PrintSale(SaleDto sale)
    {
        Console.WriteLine($"Id: {sale.Id}, SaleDate: {sale.Date}, Total: {sale.Total:F2}");

        foreach(var item in sale.Items)
        {
            Console.WriteLine($"  ProductId: {item.ProductId}, Quantity: {item.Quantity}, Price: {item.UnitPrice:F2}");
        }
    }
}