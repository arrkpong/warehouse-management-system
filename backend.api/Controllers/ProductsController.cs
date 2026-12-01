using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;
using Warehouse.Api.DTOs.Products;
using Warehouse.Api.Models;

namespace Warehouse.Api.Controllers;

// Provides the product CRUD endpoints used by the warehouse screen.
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll()
    {
        // Project entities to a response DTO so persistence-only fields such as
        // RowVersion are not included in the public API response.
        var products = await _context.Products
            .OrderBy(product => product.Id)
            .Select(product => new ProductResponse(
                product.Id,
                product.Sku,
                product.Name,
                product.Unit,
                product.Quantity,
                product.CreatedBy,
                product.UpdatedBy,
                product.CreatedAtUtc,
                product.UpdatedAtUtc))
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
    {
        // Return 404 when the requested product does not exist.
        var product = await _context.Products
            .Where(product => product.Id == id)
            .Select(product => new ProductResponse(
                product.Id,
                product.Sku,
                product.Name,
                product.Unit,
                product.Quantity,
                product.CreatedBy,
                product.UpdatedBy,
                product.CreatedAtUtc,
                product.UpdatedAtUtc))
            .FirstOrDefaultAsync();

        if (product is null)
        {
            return NotFound(new { message = "Product not found." });
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(ProductRequest request)
    {
        // A product starts with zero stock. Quantity changes go through the
        // stock endpoints so each change can be recorded as a transaction.
        var product = new Product
        {
            Sku = request.Sku.Trim(),
            Name = request.Name.Trim(),
            Unit = request.Unit.Trim(),
            Quantity = 0,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = User.Identity?.Name,
        };

        _context.Products.Add(product);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException
            { Number: 2601 or 2627 })
        {
            // The database unique index prevents duplicate SKUs. Convert its
            // SQL Server error into a client-friendly HTTP 409 response.
            return Conflict(new { message = "SKU already exists." });
        }

        var response = new ProductResponse(
            product.Id,
            product.Sku,
            product.Name,
            product.Unit,
            product.Quantity,
            product.CreatedBy,
            product.UpdatedBy,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);

        // Return 201 and a Location header pointing to the new product.
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductRequest request)
    {
        // Product updates change descriptive fields only; stock is changed
        // through StockIn/StockOut so the transaction history stays accurate.
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound(new { message = "Product not found." });
        }

        product.Sku = request.Sku.Trim();
        product.Name = request.Name.Trim();
        product.Unit = request.Unit.Trim();
        product.UpdatedAtUtc = DateTime.UtcNow;
        product.UpdatedBy = User.Identity?.Name;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request changed this row after it was read. Ask the
            // client to reload and retry instead of silently overwriting it.
            return Conflict(new { message = "Please try again." });
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqlException
            { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "SKU already exists." });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound(new { message = "Product not found." });
        }

        // Keep products that still have stock or history. Deleting them would
        // make inventory balances or past transactions unreliable.
        var hasTransactions = await _context.StockTransactions
            .AnyAsync(transaction => transaction.ProductId == id);

        if (product.Quantity > 0 || hasTransactions)
        {
            return Conflict(new
            {
                message = "Products with stock or transaction history cannot be deleted.",
            });
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
