namespace Contracts.Requests;

public record SearchOffersRequest(
    string? Brand,
    string? Model,
    string? SupplierName
);