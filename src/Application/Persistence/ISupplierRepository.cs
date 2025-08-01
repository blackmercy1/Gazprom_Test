using GazpromBackendTest.Application.Responses;

namespace GazpromBackendTest.Application.Persistence;

public interface ISupplierRepository
{
    Task<List<PopularSupplierResponseDto>> GetPopularSuppliersAsync(
        int count, 
        CancellationToken cancellationToken);
}