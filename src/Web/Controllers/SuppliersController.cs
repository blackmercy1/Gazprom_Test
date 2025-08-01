using Contracts.Responses;
using GazpromBackendTest.Application.Queries;
using Microsoft.AspNetCore.Mvc;

namespace GazpromBackendTest.Web.Controllers;

[Produces("application/json")]
public class SuppliersController(ISender mediator, IMapper mapper) : ApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<PopularSupplierResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPopularSuppliersAsync(CancellationToken cancellationToken)
    {
        var query = new GetPopularSuppliersQuery();
        var result = await mediator.Send(query, cancellationToken);
        
        return result.Match(
            offer => Ok(mapper.Map<List<PopularSupplierResponse>>(offer)),
            error => Problem(error));
    }
}