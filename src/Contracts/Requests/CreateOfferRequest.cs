namespace Contracts.Requests;

public record CreateOfferRequest(
    string Brand,
    string Model,
    DateTime RegistrationDate,
    int SupplierId
);