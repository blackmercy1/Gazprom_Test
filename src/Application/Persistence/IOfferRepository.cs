using GazpromBackendTest.Domain.Entities;

namespace GazpromBackendTest.Application.Persistence;

public interface IOfferRepository
{
    Task<Offer> AddAsync(Offer offer, CancellationToken cancellationToken);
    Task<(IEnumerable<Offer> Offers, int TotalCount)> SearchAsync(
        string brand,
        string model,
        string supplierName,
        CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}