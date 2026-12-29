.NET Core and ASP.NET Core
1. What is .NET Core?
.NET Core is a Microsoft's modern, modular software platform built for creating fast, scalable applications that execute consistently across operating systems, including Windows, Linux, and macOS.

It supplies the Common Language Runtime (CLR), base class libraries, and command-line tools required to develop, compile, and host programs written primarily in C#, F#, or Visual Basic.

Key features

Unified cross-platform runtime: Build once and deploy to Linux containers, macOS workstations, or Windows servers.

Community-driven & open-source: Maintained openly on GitHub under the .NET Foundation.

Built for cloud scale: Optimized memory footprint and fast startup times suited for microservices and containers.

Versatile workloads: Powers REST APIs, Blazor web apps, background workers, IoT solutions, and desktop software.

Note: Starting with version 5, Microsoft unified the platform and dropped the "Core" branding—it is now simply called .NET (e.g., .NET 8, .NET 9).

2. What is MVC in ASP.NET?
MVC (Model--View--Controller) is an architectural pattern that divides a web application into three distinct layers to keep UI rendering cleanly decoupled from application logic.

Main components
Component        Responsibility

Model        Defines the data structures, validation rules, and domain state.
View         Renders the visual presentation (typically Razor .cshtml templates outputting HTML).
Controller   Intercepts incoming HTTP requests, coordinates with models/services, and returns the right response.

How MVC works
When a user interacts with a browser, an HTTP request is sent to the Controller. The Controller queries or modifies the Model based on the request, receives the updated state back, and passes that data to the View. Finally, the View renders the HTML and sends it back to the user's browser.

Example: In an e-commerce catalog application:

Product is the Model.

A Razor page listing product cards is the View.

ProductsController handles routes like browsing categories or viewing item details.

Why use MVC?

Promotes clean separation of concerns across teams.

Simplifies unit testing of business logic independently from the UI.

Gives developers full control over HTML markup, routing, and SEO.

3. What is Web API in .NET Core?
A Web API is a service layer exposed over HTTP that enables different clients—such as Single Page Applications (Angular/React), mobile apps, or other backend services—to read and modify data programmatically, usually exchanging payloads in JSON.

Clients interact with API endpoints using standard HTTP verbs.

Common HTTP methods
Method     Purpose             Example

GET      Fetch resources     Get all products
POST     Create a resource   Submit a new order
PUT      Replace/update      Edit product pricing
DELETE   Remove a resource   Cancel an order

How a Web API request works
A client application sends an HTTP request (often with a JSON payload) to an ASP.NET Core Web API endpoint. The API passes the request to Application Services for business logic processing, which then interacts with the Database. Once the data is retrieved or updated, it travels back through the services to the API, which returns a structured JSON response to the client.

Example: A frontend sends GET /api/products/12. The API fetches the product record and responds with HTTP 200 OK and a JSON body.

MVC vs Web API: MVC renders complete HTML views on the server for browsers, whereas a Web API serves raw structured data (typically JSON) so client applications can handle rendering.

4. What is Entity Framework?
Entity Framework (EF) is an Object-Relational Mapper (ORM) that bridges the gap between object-oriented C# code and relational databases. Rather than manually writing repetitive SQL queries and mapping column readers, developers manipulate strongly typed C# objects directly.

For instance, a Product class maps to a Products database table, and its properties map to columns.

Basic idea
Your application interacts with C# Domain Classes, which Entity Framework automatically translates into SQL commands executed against the SQL Database. When data comes back from the database, EF maps those rows back into C# objects for your code to use.

Example using Entity Framework Core:

C#
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
A DbContext coordinates the database connection and tracks entity changes:

C#
public class StoreDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();

    public StoreDbContext(DbContextOptions<StoreDbContext> options)
        : base(options) { }
}
DbSet<Product> acts like an in-memory collection representing the Products table that you can query and update using C#.

5. What are the advantages of using EF Core?
Entity Framework Core (EF Core) is the lightweight, extensible, cross-platform evolution of Entity Framework designed for modern .NET workloads.

Advantages
Strongly typed queries with LINQ: Catch query mistakes at compile time instead of discovering broken SQL strings at runtime.

Schema migrations: Version-control your database structure directly alongside your C# source code.

Automatic change tracking: EF Core monitors modified properties and generates targeted UPDATE statements automatically.

Rapid development: Cuts down boilerplate data-access code for standard CRUD operations.

Provider flexibility: Switch or target SQL Server, PostgreSQL, SQLite, MySQL, and Cosmos DB using interchangeable provider packages.

Async-first design: Built-in async/await APIs keep web servers responsive under heavy concurrent traffic.

Easier refactoring: Renaming a model property updates references safely across queries with IDE tooling.

Example: CRUD using EF Core
C#
// Create
context.Products.Add(new Product { Name = "Mechanical Keyboard", Price = 89.99m });
await context.SaveChangesAsync();

// Read
var products = await context.Products
    .Where(p => p.Price < 100m)
    .ToListAsync();

// Update
var product = await context.Products.FindAsync(1);
if (product is not null)
{
    product.Price = 79.99m;
    await context.SaveChangesAsync();
}

// Delete
var itemToRemove = await context.Products.FindAsync(1);
if (itemToRemove is not null)
{
    context.Products.Remove(itemToRemove);
    await context.SaveChangesAsync();
}