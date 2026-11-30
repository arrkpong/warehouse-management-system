// Import Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// Import the application database context.
using Warehouse.Api.Data;

// Create the application builder.
var builder = WebApplication.CreateBuilder(args);

// Register API controllers.
builder.Services.AddControllers();

// Register OpenAPI documentation services.
builder.Services.AddOpenApi();

// Read the database connection string.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

// Register the database context with SQL Server.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Build the application.
var app = builder.Build();

// Check whether the application is in development mode.
if (app.Environment.IsDevelopment())
{
    // Enable the OpenAPI endpoint.
    app.MapOpenApi();
}

// Map HTTP requests to API controllers.
app.MapControllers();

// Start the web application.
app.Run();