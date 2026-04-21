using Adoroid.Core.Application.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.InstallmentMainServices;
using Timemula.Application.Services.Features.InstallmentSubServices;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class InstallmentMainController(IInstallmentMainService service, IInstallmentSubService subService) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Add(InstallmentResultResource resource, CancellationToken cancellationToken)
    {
        var response = await service.Add(resource, cancellationToken);
        if (response.Success)
        {
            if(response.DynamicClass == null)
                return BadRequest("Installment main could not be created.");

            if(response.DynamicClass.Id == 0)
                return BadRequest("Installment main ID is invalid.");
                
            resource.MainId = response.DynamicClass.Id;

            var subResponse = await subService.Add(resource, cancellationToken);
            return FromClientMessageResponse(subResponse);
        }
        else
        {
            return BadRequest(response.ClientMessage);
        }
    }

    [HttpPut]
    public async Task<IActionResult> Update(InstallmentResultResource resource, CancellationToken cancellationToken)
    {
        var response = await service.Update(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(long id, CancellationToken cancellationToken)
    {
        var response = await service.GetDetail(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> Remove(long id, CancellationToken cancellationToken)
    {
        var response = await service.Remove(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> List(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await service.List(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByCustomer(PageRequestWithCustomerId pageRequest, CancellationToken cancellationToken)
    {
        var response = await service.ListByCustomer(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
