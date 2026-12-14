using Microsoft.EntityFrameworkCore;

namespace EcommerceApi;

public static class Seeder
{
    public static async Task FillCategories(EcommerceApiContext context)
    {
        if (context.Categories.Any())
        {
            return;
        }

        string[] categories ={ "Auto", "Motorbike", "Truck" };
        
        foreach(string name in categories)
        {
            context.Add(new Category{ Name = name });
        }
        await context.SaveChangesAsync();
    }
    public static async Task FillProducts(EcommerceApiContext context)
    {
        if (context.Products.Any())
        {
            return;
        }

        string[] products = { "Fiat Panda", "Volkswagen Golf", "BMW 320d", "Vespa Primavera", "Honda CB500F", "Volvo FH16"};

        List<Category> categories = await context.Categories.OrderBy(c => c.Id).ToListAsync();

        int[] categoryPick = { 0, 0, 0, 1, 1, 2 };

        decimal[] prices = { 13000m, 28000m, 45000m, 3500m, 7500m, 95000m };

        for(int i = 0; i < products.Length; i++)
        {
            string name = products[i];

            Category category = categories[categoryPick[i]];

            decimal price = prices[i];

            int stock = 10;
            
            context.Products.Add(new Product{ Name = name, CategoryId = category.Id, Price = price, Stock = stock});
        }
        await context.SaveChangesAsync();
    }
}