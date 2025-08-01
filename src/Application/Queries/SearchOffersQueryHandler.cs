using GazpromBackendTest.Application.Persistence;
using GazpromBackendTest.Domain.Entities;

namespace GazpromBackendTest.Application.Queries;

public class SearchOffersQueryHandler : IRequestHandler<SearchOffersQuery, ErrorOr<(IEnumerable<Offer> Offers, int TotalCount)>>
{
    private readonly IOfferRepository _offerRepository;

    public SearchOffersQueryHandler(IOfferRepository offerRepository)
    {
        _offerRepository = offerRepository;
    }

    public async Task<ErrorOr<(IEnumerable<Offer> Offers, int TotalCount)>> Handle(
        SearchOffersQuery request,
        CancellationToken cancellationToken)
    {
        return await _offerRepository.SearchAsync(
            request.Brand,
            request.Model,
            request.SupplierName,
            cancellationToken);
    }
}