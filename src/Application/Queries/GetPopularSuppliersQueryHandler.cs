using GazpromBackendTest.Application.Persistence;
using GazpromBackendTest.Application.Responses;

namespace GazpromBackendTest.Application.Queries;

public class GetPopularSuppliersQueryHandler 
    : IRequestHandler<GetPopularSuppliersQuery, ErrorOr<List<PopularSupplierResponseDto>>>
{
    private readonly ISupplierRepository _supplierRepository;

    public GetPopularSuppliersQueryHandler(ISupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<ErrorOr<List<PopularSupplierResponseDto>>> Handle(
        GetPopularSuppliersQuery request, 
        CancellationToken cancellationToken)
    {
        var suppliers =
            await _supplierRepository.GetPopularSuppliersAsync(3, cancellationToken);
        return suppliers;
    }
}

