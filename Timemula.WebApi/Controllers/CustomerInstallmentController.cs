using Adoroid.Core.Application.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.CustomerInstallmentServices;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class CustomerInstallmentController(ICustomerInstallmentService service) : ApiControllerBase
{
    private readonly ICustomerInstallmentService _service = service;

    [HttpPost]
    public async Task<IActionResult> Add(CustomerInstallmentResource resource)
    {
        var response = await _service.Add(resource);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> AddManuel(CustomerInstallmentRequestModel resource)
    {
        var response = await _service.AddManuel(resource);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(CustomerInstallmentRequestModel resource, CancellationToken cancellationToken)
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

    [HttpPost]
    public async Task<IActionResult> List(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.List(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> ListByCustomer(PageRequestWithCustomerId pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.ListByCustomer(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
