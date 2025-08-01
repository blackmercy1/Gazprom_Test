using GazpromBackendTest.Application.Common.Interfaces;
using GazpromBackendTest.Domain.Entities;
using GazpromBackendTest.Application.Persistence;

namespace GazpromBackendTest.Application.Commands;

public class CreateOfferCommandHandler : IRequestHandler<CreateOfferCommand, ErrorOr<Offer>>
{
    private readonly IOfferRepository _offerRepository;

    public CreateOfferCommandHandler(
        IOfferRepository offerRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _offerRepository = offerRepository;
    }

    public async Task<ErrorOr<Offer>> Handle(CreateOfferCommand request, CancellationToken cancellationToken)
    {
        var offer = new Offer(
            request.Brand,
            request.Model,
            request.SupplierId,
            request.RegistrationDate
        );
        
        await _offerRepository.AddAsync(offer, cancellationToken);
        await _offerRepository.SaveChangesAsync(cancellationToken);

        return offer;
    }
}