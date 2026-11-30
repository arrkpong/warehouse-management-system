// Import data validation attributes.
using System.ComponentModel.DataAnnotations;

// Define the namespace for data transfer objects.
namespace Warehouse.Api.DTOs;

// Represent stock movement requests.
public class StockRequest
{
    // Require a valid product ID.
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    // Require a positive stock quantity.
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    // Allow an optional note with a maximum length of 500.
    [MaxLength(500)]
    public string? Note { get; set; }
}