using Adoroid.Core.Application.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.InstallmentSubServices;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class InstallmentSubController(IInstallmentSubService service) : ApiControllerBase
{
    private readonly IInstallmentSubService _service = service;

    [HttpPost]
    public async Task<IActionResult> Add(InstallmentResultResource resource, CancellationToken cancellationToken)
    {
        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(InstallmentSubRequestModel resource, CancellationToken cancellationToken)
    {
        var response = await _service.Update(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(long id, CancellationToken cancellationToken)
    {
        var response = await _service.GetDetail(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> Remove(long id, CancellationToken cancellationToken)
    {
        var response = await _service.Remove(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> List(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.List(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByMain(PageRequestWithInstallmentMainIdRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.ListByMain(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
