// Import ASP.NET Core MVC features.
using Microsoft.AspNetCore.Mvc;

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
[Route("api/stock")]
public class StockController : ControllerBase
{
    // Store the database context.
    private readonly AppDbContext _context;

    // Receive the database context through dependency injection.
    public StockController(AppDbContext context)
    {
        // Assign the database context.
        _context = context;
    }

    // POST: /api/stock/in
    [HttpPost("in")]
    public async Task<IActionResult> StockIn(StockRequest request)
    {
        // Find the product by its primary key.
        var product = await _context.Products
            .FindAsync(request.ProductId);

        // Check whether the product exists.
        if (product is null)
        {
            // Return HTTP 404 if the product is not found.
            return NotFound(new { message = "Product not found." });
        }

        // Prevent integer overflow.
        if (request.Quantity > int.MaxValue - product.Quantity)
        {
            // Return HTTP 409 if the stock exceeds the limit.
            return Conflict(new { message = "Quantity exceeds limit." });
        }

        // Increase the current stock quantity.
        product.Quantity += request.Quantity;

        // Create a stock-in transaction.
        var transaction = new StockTransaction
        {
            // Reference the related product.
            ProductId = product.Id,

            // Set the movement type to In.
            Type = "In",

            // Set the received quantity.
            Quantity = request.Quantity,

            // Set the optional transaction note.
            Note = request.Note,

            // Set the transaction time in UTC.
            CreatedAtUtc = DateTime.UtcNow
        };

        // Add the transaction to the change tracker.
        _context.StockTransactions.Add(transaction);

        // Attempt to save the stock changes.
        try
        {
            // Save the stock quantity and transaction history together.
            await _context.SaveChangesAsync();
        }
        // Handle concurrent stock updates.
        catch (DbUpdateConcurrencyException)
        {
            // Return HTTP 409 if another request changed the stock.
            return Conflict(new { message = "Please try again." });
        }

        // Return HTTP 200 after a successful stock movement.
        return Ok(new { message = "Stock in successful." });
    }

    // POST: /api/stock/out
    [HttpPost("out")]
    public async Task<IActionResult> StockOut(StockRequest request)
    {
        // Find the product by its primary key.
        var product = await _context.Products
            .FindAsync(request.ProductId);

        // Check whether the product exists.
        if (product is null)
        {
            // Return HTTP 404 if the product is not found.
            return NotFound(new { message = "Product not found." });
        }

        // Check whether enough stock is available.
        if (product.Quantity < request.Quantity)
        {
            // Return HTTP 409 if the stock is insufficient.
            return Conflict(new { message = "Insufficient stock." });
        }

        // Decrease the current stock quantity.
        product.Quantity -= request.Quantity;

        // Create a stock-out transaction.
        var transaction = new StockTransaction
        {
            // Reference the related product.
            ProductId = product.Id,

            // Set the movement type to Out.
            Type = "Out",

            // Set the issued quantity.
            Quantity = request.Quantity,

            // Set the optional transaction note.
            Note = request.Note,

            // Set the transaction time in UTC.
            CreatedAtUtc = DateTime.UtcNow
        };

        // Add the transaction to the change tracker.
        _context.StockTransactions.Add(transaction);

        // Attempt to save the stock changes.
        try
        {
            // Save the stock quantity and transaction history together.
            await _context.SaveChangesAsync();
        }
        // Handle concurrent stock updates.
        catch (DbUpdateConcurrencyException)
        {
            // Return HTTP 409 if another request changed the stock.
            return Conflict(new { message = "Please try again." });
        }

        // Return HTTP 200 after a successful stock movement.
        return Ok(new { message = "Stock out successful." });
    }

    // GET: /api/stock/transactions
    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions(string? type)
    {
        // Create a query for stock transactions.
        var query = _context.StockTransactions.AsQueryable();

        // Check whether a transaction type was provided.
        if (type is not null)
        {
            // Validate the transaction type.
            if (type != "In" && type != "Out")
            {
                // Return HTTP 400 for an invalid transaction type.
                return BadRequest(new { message = "Invalid transaction type." });
            }

            // Filter transactions by type.
            query = query.Where(t => t.Type == type);
        }

        // Retrieve matching transactions.
        var transactions = await query

            // Sort transactions by time from newest to oldest.
            .OrderByDescending(t => t.CreatedAtUtc)

            // Use the ID to sort transactions with the same time.
            .ThenByDescending(t => t.Id)

            // Select fields for the API response.
            .Select(t => new
            {
                // Include the transaction ID.
                t.Id,

                // Include the related product ID.
                t.ProductId,

                // Include the product code.
                t.Product.Sku,

                // Include the product name.
                ProductName = t.Product.Name,

                // Include the transaction type.
                t.Type,

                // Include the movement quantity.
                t.Quantity,

                // Include the optional note.
                t.Note,

                // Include the transaction time.
                t.CreatedAtUtc
            })

            // Execute the query asynchronously.
            .ToListAsync();

        // Return HTTP 200 with the transaction history.
        return Ok(transactions);
    }
}