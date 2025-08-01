using GazpromBackendTest.Application.Persistence;
using GazpromBackendTest.Application.Responses;
using GazpromBackendTest.Infrastructure.Common.Persistence;

namespace GazpromBackendTest.Infrastructure.Persistence.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly GazpromDbContext _context;

    public SupplierRepository(GazpromDbContext context)
    {
        _context = context;
    }

    public async Task<List<PopularSupplierResponseDto>> GetPopularSuppliersAsync(
        int count,
        CancellationToken cancellationToken)
    {
        return await _context.Suppliers
            .AsNoTracking()
            .OrderByDescending(s => s.Offers.Count)
            .Take(count)
            .Select(s => new PopularSupplierResponseDto(
                s.Name,
                s.Offers.Count
            ))
            .ToListAsync(cancellationToken);
    }
}