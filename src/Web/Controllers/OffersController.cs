using Contracts.Requests;
using Contracts.Responses;
using GazpromBackendTest.Application.Commands;
using GazpromBackendTest.Application.Queries;
using Microsoft.AspNetCore.Mvc;

namespace GazpromBackendTest.Web.Controllers;

[Produces("application/json")]
public class OffersController(IMapper mapper, ISender mediator) : ApiController
{
    [HttpPost]
    [ProducesResponseType(typeof(OfferResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateOfferRequest request, 
        CancellationToken cancellationToken)
    {
        var command = mapper.Map<CreateOfferCommand>(request);
        
        var result = await mediator.Send(command, cancellationToken);

        return result.Match(
            offer => Ok(mapper.Map<OfferResponse>(offer)),
            error => Problem(error));
    }
    
    [HttpGet]
    [ProducesResponseType(typeof(SearchOffersResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SearchAsync(
        [FromQuery] SearchOffersRequest request,
        CancellationToken cancellationToken)
    {
        var query = mapper.Map<SearchOffersQuery>(request);
        var result = await mediator.Send(query, cancellationToken);
        var (offers, totalCount) = result.Value;
        
        var response = new SearchOffersResponse(
            Offers: mapper.Map<IEnumerable<OfferResponse>>(offers),
            TotalCount: totalCount
        );
        
        return Ok(response);
    }
}