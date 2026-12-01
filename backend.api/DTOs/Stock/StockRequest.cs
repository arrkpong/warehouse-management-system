using System.ComponentModel.DataAnnotations;

namespace Warehouse.Api.DTOs.Stock;

// Request body shared by the stock-in and stock-out endpoints.
// Range attributes reject invalid IDs or quantities before business logic runs.
public class StockRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}
