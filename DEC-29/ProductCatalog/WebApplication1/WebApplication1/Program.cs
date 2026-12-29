using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;

var builder = WebApplication.CreateBuilder(args);

var corsPolicyName = "AngularClientPolicy";
var connectionString = builder.Configuration.GetConnectionString("ProductAPIContext")
    ?? throw new InvalidOperationException("Missing connection string: 'ProductAPIContext'.");

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ProductAPIContext>(opts =>
    opts.UseSqlServer(connectionString));

builder.Services.AddCors(opts =>
{
    opts.AddPolicy(corsPolicyName, p =>
        p.WithOrigins("http://localhost:4200")
         .AllowAnyMethod()
         .AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors(corsPolicyName);
app.UseAuthorization();
app.MapControllers();

app.Run();