# Ecommerce API

**C# Web API + Console Application | ASP.NET Core | Entity Framework Core (Code-First) | SQL Server**

A small shop backend built to store categories, products and sales in a SQL Server database and that offers them through a REST API. A console application (built with Spectre.Console) uses the API, so the whole project is two programs: the API keeps the data and the rules, and the console is only a user interface on top of it.

What you can do with it:

- Manage **categories** and **products**: list, get one, create, and hide or show them (nothing is ever really deleted)
- Create **sales** with several lines (a product and a quantity each), with a stock check and the price saved at the moment of the sale
- **Page, filter and sort** the lists of products and sales
- Try every endpoint, including the error cases, with the Postman collection in the `Postman` folder

---

## How to Run

You need the .NET SDK (the projects use net10.0), SQL Server (Express or LocalDB), and the Entity Framework command line tool:

```
dotnet tool install --global dotnet-ef
```

1. Clone the repository.
2. Open `appsettings.json` in the API project (`EcommerceApi`) and put your own SQL Server in the connection string. The default is:
   ```json
   "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=EcommerceApi;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
   If the connection fails, check that the SQL Server service (and the SQL Server Browser service for a named instance like SQLEXPRESS) is running.
3. From the API folder (`EcommerceApi`), create the database with the migrations that are in the repository:
   ```
   dotnet ef database update
   ```
4. Still in the API folder, start the API:
   ```
   dotnet run
   ```
   The API runs at `http://localhost:5292` (check the "Now listening on" line). On the first start it fills the empty database with 3 categories (Auto, Motorbike, Truck) and 6 products with a stock of 10 each. Swagger is at `http://localhost:5292/swagger`.
5. Open a second terminal, go to the solution folder and start the console app:
   ```
   dotnet run --project EcommerceConsole
   ```

Both programs have to run at the same time, so start the API first. If your API uses a different port, change the address in one place: `ApiClient.cs` in the console project.

### Postman

1. Import `Postman/Ecommerce.postman_collection.json` into Postman.
2. The collection has a variable `baseUrl` (`http://localhost:5292`). Change it if your port is different.
3. The requests are grouped by controller. Every group has a sub-folder with the error cases (bad input, missing ids, not enough stock).

The collection was written for the freshly seeded database. Run the requests from top to bottom once. Some requests change data: "Create sale" lowers the stock, so running it many times will eventually give "Insufficient stock" errors. "Get sale" asks for sale 1, which only exists after the first sale has been created. To start again, drop the database (`dotnet ef database drop`) and run `dotnet ef database update` again.

---

## What the App Does

### The API

| Verb | Address | What it does | Success | Errors |
|---|---|---|---|---|
| GET | `api/categories` | List the visible categories | 200 | |
| GET | `api/categories/{id}` | Get one category | 200 | 404 |
| POST | `api/categories` | Create a category | 201 | 400 |
| PATCH | `api/categories/{id}` | Hide or show a category | 204 | 400, 404 |
| GET | `api/products` | List products (page, filter, sort) | 200 | 400 |
| GET | `api/products/{id}` | Get one product | 200 | 404 |
| POST | `api/products` | Create a product | 201 | 400 |
| PATCH | `api/products/{id}` | Hide or show a product | 204 | 400, 404 |
| GET | `api/sales` | List sales (page, sort) | 200 | 400 |
| GET | `api/sales/{id}` | Get one sale with its lines and total | 200 | 404 |
| POST | `api/sales` | Create a sale | 201 | 400 |

The query string options of the two lists:

- `page` (default 1) and `pageSize` (default 10, maximum 100)
- `sort` and `descending` (default false). Products can be sorted by `Id`, `Name`, `Price` or `Stock`. Sales can be sorted by `Id`, `Date`, `LineCount` (number of lines in a sale) or `TotalQuantity` (number of products in a sale)
- `categoryId` (products only) shows only the products of one category

Hide and show use a small body: `{"hidden": true}` or `{"hidden": false}`. Creating a sale uses a list of lines:

```json
{ "items": [ { "productId": 1, "quantity": 2 }, { "productId": 4, "quantity": 1 } ] }
```

### The console app

The console has a main menu with three sub-menus, which you move through with the arrow keys:

- **Categories:** list, get one, create, hide or show
- **Products:** list (asks for page, page size, sort order and an optional category), get one, create, hide or show
- **Sales:** list, get one, create

When you create a sale, you pick a category, then a product from it, then a quantity, and you can keep adding products from any category. Typing `0` at the category question finishes the sale, and typing `0` at the product question goes back to the categories. After each action the app waits for a key press, so you can read the result before the menu comes back.

The console never touches the database. It sends requests to the API and shows what comes back. If the API answers with an error, the app shows the status code and the reason from the API. If the API is not running, the app shows an error message and keeps going instead of crashing. Decimal numbers, like prices, are typed with a dot (`12.50`).

---

## How It Works

### The layers

```
Console app  --HTTP-->  Controller  -->  Service  -->  DbContext (EF Core)  -->  SQL Server
```

- **Controllers** only deal with HTTP: they receive the request, call the service, and choose the status code (`200`, `201`, `204`, `400`, `404`).
- **Services** are the only classes that use the database context. They hold the rules (for example the stock check) and the queries.
- **The DbContext** (EF Core, Code-First) turns the C# classes into tables. The structure of the database comes from the migrations in the repository.
- Everything is connected with dependency injection: the services and the context are registered in `Program.cs` and arrive through the constructors.

### Models and DTOs

The tables are `Categories`, `Products`, `Sales` and `SaleItems`. A category has many products. A sale contains many products, and a product can be part of many sales, which is a many-to-many relation. It is built with an own table, `SaleItem`, which holds the product, the quantity and the price of one line of a sale.

The API never sends or receives the model classes directly. It uses **DTOs** (small classes made only for the API):

- **Output DTOs** show only what the client needs and avoid loops between related objects when the data is turned into JSON.
- **Input DTOs** contain only the fields the client is allowed to set, and carry the validation rules (`[Required]`, `[Range]`, `[StringLength]`, `[MinLength]`). Invalid input is refused with a `400` before it reaches the service.

### How a sale is created

1. The client sends the list of lines (product and quantity).
2. The service loads the requested products. A product that does not exist, or is hidden, or belongs to a hidden category, counts as "does not exist".
3. For every line it checks that the stock is enough. If the same product appears twice in one order, the quantities are added up first, so the stock cannot go below zero.
4. Only if all lines are fine, the sale is built: the stock of each product is lowered and the **current price is copied into the sale line** (`UnitPrice`).
5. Everything is saved with one `SaveChangesAsync()`, so a sale is saved completely or not at all.
6. The total is calculated in C# and rounded to two decimals.

### Pagination, filtering and sorting

The lists are built as a query step by step (`AsQueryable()`): first the filter, then the sort, then `Skip` and `Take` for the page. Nothing is sent to the database until the end, so SQL Server does the work. The sort field is chosen with a stored rule (`Expression<Func<Product, object>>`), so one `OrderBy` or `OrderByDescending` line serves all the options. A second sort by `Id` is always added, so that items with the same value (for example the same price) always come in the same order and no item is skipped or repeated between pages.

---

## Architectural Choices

- **The price is copied into the sale line.** If a product's price changed later, old sales would change too. Copying it keeps every sale correct forever. For the same reason the API has **no endpoint to update a product**, and the price cannot be changed.
- **Nothing is deleted, things are hidden (soft delete).** Categories, products and sales have an `IsDeleted` flag, and a global query filter in the context removes the hidden rows from every normal query. Hide and show use `IgnoreQueryFilters()`, so a hidden item can still be found and shown again. This keeps old sales valid, because they still point to products that exist.
- **Hiding a category also hides its products.** Hidden categories are treated as if they did not exist: their products disappear from the list and from get-by-id, they cannot be bought, and no new product can be created in them. Existing sales stay untouched, because a sale is history.
- **One service layer, thin controllers.** Controllers decide the HTTP answer, and the services do the work. This keeps the rules in one place and the controllers easy to read.
- **Services return the result and the reason.** The sale service returns a tuple `(SaleDto?, string?)`, so the controller can answer `201` with the sale or `400` with the reason.
- **The limits of the page size** (1 to 100) stop a client from asking for the whole table at once.
- **The seed only fills empty tables**, so starting the API again never duplicates data.
- **In the console app**, one shared `HttpClient` with the address in one place (`ApiClient`), one service class per controller, and the checks that matter stay in the API, because any client can call it, not only this console.

### Limits

- There is no login and no users: everyone can do everything.
- Sales cannot be changed or deleted, and products cannot be updated (on purpose, see above).
- The sale screen of the console shows the first 99 products of the chosen category.
- The console shows the error text from the API as it comes, which is raw JSON for validation errors.
- The Postman collection expects a freshly seeded database (see above).

---

## Reflection

1. This was the second project in which I built an API and a console app that uses it, so it was partly a refresher project, with some new features like the many-to-many relation. The hardest thing to implement was the sorting. I had to learn how to use `Expression<Func<Product, object>>` to choose the sort field, together with a boolean that decides whether the order is descending.
2. I learned a lot from this project. Some examples are the many-to-many relation and the PATCH method, which changes only one part of an existing resource (here the hidden flag) without sending the whole object again.
3. If I started this project again, I would probably approach it in the same way. I am not an expert, but the more APIs and user interfaces I build, the more confident I get in what I am doing and what I can do. For where I am right now, I am happy with the result.
4. If I kept working on it, I would give the user more freedom, first with more ways to change data such as prices and stock, and later with a login that tells an admin and a client apart.
