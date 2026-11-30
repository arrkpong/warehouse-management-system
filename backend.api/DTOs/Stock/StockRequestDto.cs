using System.ComponentModel.DataAnnotations;

namespace Warehouse.Api.DTOs.Stock;

public class StockRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}