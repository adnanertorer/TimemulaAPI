using Adoroid.Core.Application.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.CustomerLessonServices;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.BusinessResults;
using Timemula.Domain.Entities;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class CustomerLessonController(ICustomerLessonService service) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Add(CustomerLesson resource, CancellationToken cancellationToken)
    {
        var response = await service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(CustomerLesson resource, CancellationToken cancellationToken)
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

    [HttpPost]
    public async Task<IActionResult> ListByCustomerTemp(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await service.ListByCustomerTemp(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByPackage(PageRequestWithCustomerIdAndUniqueKey pageRequest, CancellationToken cancellationToken)
    {
        var response = await service.ListByPackage(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> TempToActual(PageRequestWithCustomerIdAndUniqueKey pageRequest, CancellationToken cancellationToken)
    {
        var response = await service.TempToActual(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByFilter(FilterResource resource, CancellationToken cancellationToken)
    {
        var response = await service.ListByFilter(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken)
    {
        var response = await service.ListByFilterMultiTime(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> AddRange(List<CustomerLesson> resource, CancellationToken cancellationToken)
    {
        var response = await service.AddRange(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> ListCustomerDayNames(long basicInfoId, CancellationToken cancellationToken)
    {
        var response = await service.ListCustomerDayNames(basicInfoId, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetCustomerDayDetail(string unicKey, CancellationToken cancellationToken)
    {
        var response = await service.GetCustomerDayDetail(unicKey, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ApproveChange(ChangePackageResource resource, CancellationToken cancellationToken)
    {
        var response = await service.ApproveChange(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateChangeProgram(List<FilterResponse> resource, CancellationToken cancellationToken)
    {
        var response = await service.UpdateChangeProgram(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> TotalCustomerLesson(CancellationToken cancellationToken)
    {
        var response = await service.TotalCustomerLessons(cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> TotalCustomerPackages(CancellationToken cancellationToken)
    {
        var response = await service.TotalCustomerPackages(cancellationToken);
        return FromClientMessageResponse(response);
    }
}
