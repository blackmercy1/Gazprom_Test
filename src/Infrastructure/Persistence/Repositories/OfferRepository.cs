using GazpromBackendTest.Application.Persistence;
using GazpromBackendTest.Domain.Entities;
using GazpromBackendTest.Infrastructure.Common.Persistence;

namespace GazpromBackendTest.Infrastructure.Persistence.Repositories;

public class OfferRepository : IOfferRepository
{
    private readonly GazpromDbContext _context;

    public OfferRepository(GazpromDbContext context) => _context = context;

    public async Task<Offer> AddAsync(
        Offer offer,
        CancellationToken cancellationToken)
    {
        var addedOffer = await _context.Offers.AddAsync(offer, cancellationToken);
        return addedOffer.Entity;
    }

    public async Task<(IEnumerable<Offer> Offers, int TotalCount)> SearchAsync(
        string brand,
        string model,
        string supplierName, 
        CancellationToken cancellationToken)
    {
        var query = _context.Offers
            .Include(o => o.Supplier)
            .AsQueryable();

        if (!string.IsNullOrEmpty(brand))
            query = query.Where(o => o.Brand.Contains(brand));
        
        if (!string.IsNullOrEmpty(model))
            query = query.Where(o => o.Model.Contains(model));
        
        if (!string.IsNullOrEmpty(supplierName))
            query = query.Where(o => o.Supplier.Name.Contains(supplierName));

        var totalCount = await query.CountAsync(cancellationToken);
        var offers = await query.ToListAsync(cancellationToken);
        
        return (offers, totalCount);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken) =>
        _context.SaveChangesAsync(cancellationToken);
}