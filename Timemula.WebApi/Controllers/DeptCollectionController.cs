using Adoroid.Core.Application.Requests;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.DeptCollectionServices;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class DeptCollectionController(IDeptCollectionService service, IValidator<DeptCollectionModel> validator) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Add(DeptCollectionModel resource, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(resource, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(DeptCollectionModel resource, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(resource, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await service.Update(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> AddInstallmentDetail(InstallmentDeptCollectionResource resource, CancellationToken cancellationToken)
    {
        var response = await service.AddInstallmentDetail(resource, cancellationToken);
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
    public async Task<IActionResult> GetByFilter(PageRequestWithDeptCollectionFilterRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await service.GetByFilter(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
