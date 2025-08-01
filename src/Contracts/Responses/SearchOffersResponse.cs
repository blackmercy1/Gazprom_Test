namespace Contracts.Responses;

public record SearchOffersResponse(
    IEnumerable<OfferResponse> Offers,
    int TotalCount
);