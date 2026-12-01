using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;
using Warehouse.Api.DTOs.Stock;
using Warehouse.Api.Models;

namespace Warehouse.Api.Controllers;

[ApiController]
[Route("api/stock")]
public class StockController : ControllerBase
{
    private readonly AppDbContext _context;

    public StockController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("in")]
    public Task<IActionResult> StockIn(StockRequest request)
    {
        return MoveStock(request, stockIn: true);
    }

    [HttpPost("out")]
    public Task<IActionResult> StockOut(StockRequest request)
    {
        return MoveStock(request, stockIn: false);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions()
    {
        // Return newest movements first and include product details for display.
        var transactions = await _context.StockTransactions
            .OrderByDescending(transaction => transaction.CreatedAtUtc)
            .ThenByDescending(transaction => transaction.Id)
            .Select(transaction => new
            {
                transaction.Id,
                transaction.ProductId,
                transaction.Product.Sku,
                ProductName = transaction.Product.Name,
                transaction.Type,
                transaction.Quantity,
                transaction.Note,
                transaction.CreatedAtUtc,
            })
            .ToListAsync();

        return Ok(transactions);
    }

    // Both routes share validation, balance updates, and history creation. The
    // flag selects whether this movement adds to or subtracts from the balance.
    private async Task<IActionResult> MoveStock(StockRequest request, bool stockIn)
    {
        // A movement must reference an existing product.
        var product = await _context.Products.FindAsync(request.ProductId);
        if (product is null)
        {
            return NotFound(new { message = "Product not found." });
        }

        if (stockIn)
        {
            // Prevent integer overflow before adding the received quantity.
            if (request.Quantity > int.MaxValue - product.Quantity)
            {
                return Conflict(new { message = "Quantity exceeds limit." });
            }

            product.Quantity += request.Quantity;
        }
        else
        {
            // Do not allow a stock-out operation to make inventory negative.
            if (product.Quantity < request.Quantity)
            {
                return Conflict(new { message = "Insufficient stock." });
            }

            product.Quantity -= request.Quantity;
        }

        var now = DateTime.UtcNow;
        product.UpdatedAtUtc = now;
        product.UpdatedBy = User.Identity?.Name;

        var transaction = new StockTransaction
        {
            ProductId = product.Id,
            Type = stockIn ? "In" : "Out",
            Quantity = request.Quantity,
            Note = request.Note,
            CreatedAtUtc = now,
        };

        // Save the new product balance and its audit record together. EF Core
        // wraps a single SaveChanges call in a transaction for SQL Server.
        _context.StockTransactions.Add(transaction);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // RowVersion detected another request changing this product at the
            // same time, so return a conflict instead of losing a stock update.
            return Conflict(new { message = "Please try again." });
        }

        var message = stockIn ? "Stock in successful." : "Stock out successful.";
        return Ok(new { message });
    }
}
