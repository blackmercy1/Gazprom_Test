using GazpromBackendTest.Application.Responses;

namespace GazpromBackendTest.Application.Queries;

public record GetPopularSuppliersQuery : IRequest<ErrorOr<List<PopularSupplierResponseDto>>>;