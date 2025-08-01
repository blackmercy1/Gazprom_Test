using GazpromBackendTest.Domain.Entities;

namespace GazpromBackendTest.Application.Queries;

public record SearchOffersQuery(
    string Brand,
    string Model,
    string SupplierName) : IRequest<ErrorOr<(IEnumerable<Offer> Offers, int TotalCount)>>;
    