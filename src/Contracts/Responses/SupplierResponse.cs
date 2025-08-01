namespace Contracts.Responses;

public record SupplierResponse(
    int Id,
    string Name,
    DateTime CreatedDate);