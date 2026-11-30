// Import ASP.NET Core MVC features.
using Microsoft.AspNetCore.Mvc;

// Import SQL Server exception types.
using Microsoft.Data.SqlClient;

// Import Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// Import the database context.
using Warehouse.Api.Data;

// Import request DTOs.
using Warehouse.Api.DTOs;

// Import entity models.
using Warehouse.Api.Models;

// Define the namespace for API controllers.
namespace Warehouse.Api.Controllers;

// Enable automatic API validation.
[ApiController]

// Define the base API route.
[Route("api/products")]
public class ProductsController : ControllerBase
{
    // Store the database context.
    private readonly AppDbContext _context;

    // Receive the database context through dependency injection.
    public ProductsController(AppDbContext context)
    {
        // Assign the database context.
        _context = context;
    }

    // GET: /api/products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Retrieve products from the database.
        var products = await _context.Products

            // Sort products by ID.
            .OrderBy(p => p.Id)

            // Select fields for the API response.
            .Select(p => new
            {
                // Include the product ID.
                p.Id,

                // Include the product code.
                p.Sku,

                // Include the product name.
                p.Name,

                // Include the unit of measurement.
                p.Unit,

                // Include the current stock quantity.
                p.Quantity
            })

            // Execute the query asynchronously.
            .ToListAsync();

        // Return HTTP 200 with the product list.
        return Ok(products);
    }

    // GET: /api/products/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        // Query products from the database.
        var product = await _context.Products

            // Filter products by ID.
            .Where(p => p.Id == id)

            // Select fields for the API response.
            .Select(p => new
            {
                // Include the product ID.
                p.Id,

                // Include the product code.
                p.Sku,

                // Include the product name.
                p.Name,

                // Include the unit of measurement.
                p.Unit,

                // Include the current stock quantity.
                p.Quantity
            })

            // Return the first matching product or null.
            .FirstOrDefaultAsync();

        // Check whether the product exists.
        if (product is null)
        {
            // Return HTTP 404 if the product is not found.
            return NotFound(new { message = "Product not found." });
        }

        // Return HTTP 200 with the product information.
        return Ok(product);
    }

    // POST: /api/products
    [HttpPost]
    public async Task<IActionResult> Create(ProductRequest request)
    {
        // Create a new product entity.
        var product = new Product
        {
            // Set the product code.
            Sku = request.Sku.Trim(),

            // Set the product name.
            Name = request.Name.Trim(),

            // Set the unit of measurement.
            Unit = request.Unit.Trim(),

            // Initialize new products with zero stock.
            Quantity = 0
        };

        // Mark the product as a new entity.
        _context.Products.Add(product);

        // Attempt to save the new product.
        try
        {
            // Insert the product into the database.
            await _context.SaveChangesAsync();
        }
        // Handle duplicate product codes.
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException
            { Number: 2601 or 2627 })
        {
            // Return HTTP 409 if the product code already exists.
            return Conflict(new { message = "SKU already exists." });
        }

        // Return HTTP 201 with the created product.
        return CreatedAtAction(
            // Reference the method for retrieving the product.
            nameof(GetById),

            // Provide the ID of the created product.
            new { id = product.Id },

            // Return the created product information.
            new
            {
                // Include the generated product ID.
                product.Id,

                // Include the product code.
                product.Sku,

                // Include the product name.
                product.Name,

                // Include the unit of measurement.
                product.Unit,

                // Include the initial stock quantity.
                product.Quantity
            });
    }

    // PUT: /api/products/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, ProductRequest request)
    {
        // Find the product by its primary key.
        var product = await _context.Products.FindAsync(id);

        // Check whether the product exists.
        if (product is null)
        {
            // Return HTTP 404 if the product is not found.
            return NotFound(new { message = "Product not found." });
        }

        // Update the product code.
        product.Sku = request.Sku.Trim();

        // Update the product name.
        product.Name = request.Name.Trim();

        // Update the unit of measurement.
        product.Unit = request.Unit.Trim();

        // Attempt to save the product changes.
        try
        {
            // Update the product in the database.
            await _context.SaveChangesAsync();
        }
        // Handle concurrent product updates.
        catch (DbUpdateConcurrencyException)
        {
            // Return HTTP 409 if another request changed the product.
            return Conflict(new { message = "Please try again." });
        }
        // Handle duplicate product codes.
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException
            { Number: 2601 or 2627 })
        {
            // Return HTTP 409 if the product code already exists.
            return Conflict(new { message = "SKU already exists." });
        }

        // Return HTTP 204 after a successful update.
        return NoContent();
    }
}