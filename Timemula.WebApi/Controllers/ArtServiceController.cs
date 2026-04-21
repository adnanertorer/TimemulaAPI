using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.ArtServiceServices;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class ArtServiceController(IArtServiceService service) : ApiControllerBase
{
    private readonly IArtServiceService _service = service;

    [HttpPost]
    public async Task<IActionResult> Add(MainServiceModel resource, CancellationToken cancellationToken)
    {
        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(MainServiceModel resource, CancellationToken cancellationToken)
    {
        var response = await _service.Update(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        var response = await _service.GetDetail(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> Remove(int id, CancellationToken cancellationToken)
    {
        var response = await _service.Remove(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> List(ArtServiceListRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.List(request, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
