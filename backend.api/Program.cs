using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers and the development OpenAPI document.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Read the connection string from configuration or user secrets instead of
// storing database credentials in source code.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Expose the API document only in Development; production endpoints remain unchanged.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Map controller routes such as /api/products and /api/stock.
app.MapControllers();
app.Run();
