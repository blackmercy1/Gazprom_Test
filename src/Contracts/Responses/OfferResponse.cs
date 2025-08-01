namespace Contracts.Responses;

public record OfferResponse(
    int Id,
    string Brand,
    string Model,
    DateTime RegistrationDate,
    int SupplierId,
    string SupplierName
);