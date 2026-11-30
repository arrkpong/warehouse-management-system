// Define the namespace for entity models.
namespace Warehouse.Api.Models;

// Represent a stock movement in the warehouse.
public class StockTransaction
{
    // Store the transaction's primary key.
    public int Id { get; set; }

    // Store the related product's foreign key.
    public int ProductId { get; set; }

    // Store the movement type: In or Out.
    public string Type { get; set; } = string.Empty;

    // Store the stock movement quantity.
    public int Quantity { get; set; }

    // Store an optional transaction note.
    public string? Note { get; set; }

    // Store the transaction time in UTC.
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Reference the related product.
    public Product Product { get; set; } = null!;
}