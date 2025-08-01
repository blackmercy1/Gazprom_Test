using Contracts.Requests;
using Contracts.Responses;
using GazpromBackendTest.Application.Commands;
using GazpromBackendTest.Application.Queries;
using GazpromBackendTest.Application.Responses;
using GazpromBackendTest.Domain.Entities;

namespace GazpromBackendTest.Web.Mapping;

public class OfferMappingProfile : Profile
{
    public OfferMappingProfile()
    {
        CreateMap<CreateOfferRequest, CreateOfferCommand>();
        CreateMap<SearchOffersRequest, SearchOffersQuery>();
        CreateMap<PopularSupplierResponseDto, PopularSupplierResponse>();
        
        CreateMap<Offer, OfferResponse>()
            .ForMember(dest => dest.SupplierName,  
                opt => opt.MapFrom(src => src.Supplier.Name));
    }
}