namespace Warehouse.Api.Models;

// One historical record for each successful stock-in or stock-out operation.
public class StockTransaction
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    // The database allows only "In" and "Out" values.
    public string Type { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
}
