# EcommerceAPI

## Project Overview

I need to create an ecommerce API for any product I want, I chose trainers. The project should have at least three tables: Products, Categories and Sales.

Requirements:

- Products, Categories and Sales tables
- Products and Sales are many to many, One sale can contain multiple products.
- Products have a price
- GET products and GET sales are paginated
- Records are soft deleted
- Postman collection with all possible requests

## Packages
- .NET 10
- ASP.NET Core Web API
- EF Core
- SQLite


## How to run
Requires the .NET 10 SDK and the EF Core CLI (`dotnet tool install --global dotnet-ef`).
```
git clone https://github.com/jcisco22/Ecommerce-API.git

cd "Ecommerce-API/EcommerceAPI"

dotnet ef database update

dotnet run --launch-profile https
```
Swagger: https://localhost:7142/swagger

Postman Collection :
Ecommerce API.postman_collection.json

## Seeding Data
I seeded the Category table with three predefined categories and the Product table with six products, each assigned to a category through its CategoryId foreign key.
For example, the Arizona Sandal product is assigned a CategoryId of 2, which links it to the Sandals category. This provided predefined data for testing the API's GET and POST endpoints without having to manually create categories and products before testing.

## Data Model
The products table is just for holding information about the product which in my case is trainers, so each row in the products table would hold the id, Name, Price and CategoryId of the trainer.

The Categories table holds the different kind of categories for the product for example as I am dealing with trainers there would be several types of trainer within the ecommerce store, For example Running shoes, tennis shoes, sandals etc... 

Sale is like the receipt of the program, it only contains two properties the Id and the Date.

SaleProducts is one line on the "receipt" which consists of the product in the sale, the Quantity of products and the PriceAtSale of the products. There is no saleProducts without Sale. 

Sale and Product don't connect to each other directly. There's a third table in between called SaleProduct and it's the only thing that actually links them.

One Sale reaching many SaleProducts, and one Product reaching many SaleProducts, is what makes this a many to many relationship.

## Endpoints

| Method | Route | Notes |
|---|---|---|
| GET | `/api/categories` | All categories |
| GET | `/api/categories/{id}` | |
| POST | `/api/categories` | |
| PUT | `/api/categories/{id}` | |
| GET | `/api/products?pageNumber=1&pageSize=10` | Paginated |
| GET | `/api/products/{id}` | |
| POST | `/api/products` | |
| PUT | `/api/products/{id}` | Name, category   |
| DELETE | `/api/products/{id}` | Soft delete |
| GET | `/api/sales?pageNumber=1&pageSize=10` | Paginated |
| GET | `/api/sales/{id}` | |
| POST | `/api/sales` | | 


## Entity Relationship Diagram


```mermaid
erDiagram
    Category ||--o{ Product : contains
    Product ||--o{ SaleProduct : appears_in
    Sale ||--|{ SaleProduct : contains 
    

        Product {
        int ProductId PK
        string ProductName
        decimal Price
        int CategoryId FK
        bool IsDeleted
        }
    Sale{
        int SaleId PK
        DateOnly Date
    }
    Category{
        int CategoryId PK
        string Name
    }
  
    SaleProduct{
        int SaleProductId PK
        int SaleId FK
        int ProductId FK
        int Quantity
        decimal PriceAtSale
    }

```
## Decisions

### Explicit join table 

I needed to use an explicit table as I had additional properties to store alongside the foreign keys and their navigation properties.

Although an implicit many to many relationship also creates a join table, EF Core manages it behind the scenes, making it unsuitable for storing additional properties such as PriceAtSale and Quantity.

### PriceAtSale

PriceAtSale is stored in the SaleProducts table to preserve the price of a product at the time of purchase.

PriceAtSale is copied from the product's current price on the server, the client never sends a price.

If only the price property existed in the project, previous sales prices would change when the price was raised or lowered. 

The brief says prices shouldn't be updated, so UpdateProductDto has no Price.

### DTOs
Category, Product and Sale each have separate DTOs, one for creating and one for displaying entities. Additional DTOs were created for updating Categories and Products.

DTOs were used to control which properties are exposed to the user and which properties are required when creating or updating an entity.

For example, when displaying products, the user does not need to see properties such as the Category navigation property, the SaleProducts collection or the IsDeleted soft delete property. These are internal properties that are not relevant to the user's request.

DTOs also prevented JSON serialization issues in the project. Returning entities directly could cause circular references because navigation properties can reference other entities that point back to the original entity. This can result in a JsonException during serialization.

Separating the DTOs from the entities also allows the API to control its requests and response structures without exposing the underlying database model.

### CategoryName on ProductDto
Someone using the API sees CategoryId: 2, but unless they already know the database, they don't know what category 2 represents. To combat this I added an additional property, Category Name which would display the Name of the category the product belonged to.


### Invalid product id in a sale / reject the whole sale 
When designing the CreateSale method in the SaleService I decided that the entire sale should be rejected if a user submits a ProductId that doesn't exist in the database.
I chose this approach because processing an order with only some of its requested products would result in an incomplete sale. Rejecting the entire sale allows the client to correct the invalid ProductId and retry the request, rather than proceeding with only the products that could be matched to existing records.

This ensures that sales are only created when all requested products have been successfully validated, preventing partially processed orders.

When creating a Product, the API checks whether the supplied CategoryId exists before saving. If it does not, the request returns a 400 Bad Request response with the message "Category does not exist."

### No SaleProducts controller
Sale lines are only created and retrieved through Sales because an individual sale line has no meaning without its associated sale. Allowing completed sales to be edited independently could also alter historical transaction records.

The SaleService handles creating the Sale and its associated SaleProduct entities together. This keeps the sale and its line items consistent, rather than allowing individual sale lines to be created or modified independently.

### Soft delete keeps sales history intact. 
Soft deletes allow products to be removed from active use while keeping their database records and sales history.

Products are the only items that can be deleted because products are likely to be discontinued. Categories would never need to be soft deleted because categories have dependants, deleting a category would leave products without one.

Sales and SaleProducts must remain accessible to preserve transaction history, including the original quantities and prices recorded at the time of purchase.

If I request a product that has been soft deleted the api returns NotFound.

The global HasQueryFilter in the context class tells the program to exclude querying products where IsDeleted is true from EF core queries, meaning they will not be returned by any product endpoints.

However, IgnoreQueryFilters() is used in the SaleService class methods GetAllAsync and GetByIdAsync to override this filter. This allows the Sales queries to include Products that have been soft deleted. Using IgnoreQueryFilters in these service methods is what makes keeping hold of records with products that no longer exist possible.

The CreateAsync method makes use of the global HasQueryFilter by ensuring that deleted products can't be added to a sale. The CreateAsync method in the SaleService does not incorporate IgnoreQueryFilters so the products will still be hidden and unable for the create method to query, users will be unable to create sales using the productId of soft deleted products.


### Sale validation
Validation was added to prevent invalid sales from being created.

The CreateSaleDto uses [Required] and [MinLength(1)] on the Items collection. This ensures that a sale request must include at least one item. Each sale item also requires a valid ProductId and a quantity of at least 1. This prevents requests from creating sale lines using non existent products or invalid quantities, any failure returns a BadRequest error (400) and the whole sale is rejected.

The SaleService also checks that every requested ProductId exists before creating the sale. If any product cannot be found, the entire sale is rejected rather than creating an incomplete order.

A sale can't list the same product twice; duplicates reject the whole sale. 

If a sale is null the controller returns a BadRequest error informing the user that "Each product must exist and appear only once in a sale."

These checks help maintain the integrity of the sales data.

### Service Layer and Dependency Injection

The API uses a service layer to separate business logic and database operations from the controllers.

Controllers handle incoming HTTP requests, calling the appropriate service method and returning the relevant HTTP response to all possible requests.

The service class handles operations such as retrieving, creating, updating and deleting entities using Entity Framework Core.

Dependency injection is used to register the services in Program.cs and provide them to the controllers through constructor injection.

This separation keeps the controllers focused on handling HTTP requests rather than containing the database logic themselves.

### Pagination
Pagination was added to control how many Product and sale entities are returned in a single request, rather than loading all records at once.

The pageNumber parameter is initialised to 1 and the pageSize parameter to 10 inside the GetAllAsync method in both controllers. This means that the default number returned is 10 records. However, this value can be customised through the URL, allowing the user to specify how many records they want to retrieve per page.

I chose to create inline parameters to incorporate pagination over a pagination class because I was only dealing with a few methods in the program that would use it, had the program had a few more uses for pagination, I would have considered creating a reusable pagination class to avoid repeating the same parameters and logic across multiple methods. 

Not creating a separate class kept the implementation relatively simple without introducing an additional class that wasn't necessary for the project's requirements.

Both controllers use Math.Clamp() to restrict the pageSize to a minimum of 1 and a maximum of 50. This prevents requests from returning an excessive number of records in a single response.

pageNumber is kept at a minimum of 1 using Math.Max, so a request for page 0 or a negative page returns the first page instead of failing.

Pages are ordered by id so each page stays consistent.


## Limitations

### No Authentication
Any client can call any endpoint, including DELETE and creating products.

### No automated tests
Endpoints were manually tested in Swagger and the Postman collection.

### Update Product
PUT products returns one 404 for two different problems, a missing product or a missing category. Separating them would need the service to report which check failed.