namespace Warehouse.Api.DTOs.Products;

// Public product shape returned by the API; database-only fields stay hidden.
public sealed record ProductResponse(
    int Id,
    string Sku,
    string Name,
    string Unit,
    int Quantity,
    string? CreatedBy,
    string? UpdatedBy,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
