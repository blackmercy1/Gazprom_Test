using GazpromBackendTest.Domain.Entities;

namespace GazpromBackendTest.Application.Commands;

public record CreateOfferCommand(
    string Brand,
    string Model,
    DateTime RegistrationDate,
    int SupplierId) : IRequest<ErrorOr<Offer>>;