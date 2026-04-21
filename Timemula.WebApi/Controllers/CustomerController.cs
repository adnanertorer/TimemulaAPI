using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.CustomerServices;
namespace Timemula.WebApi.Controllers;

[Authorize]
public class CustomerController(ICustomerService service, IValidator<CustomerModel> validator) : ApiControllerBase
{
    private readonly ICustomerService _service = service;
    private readonly IValidator<CustomerModel> _validator = validator;
    public static readonly List<CustomerModel> customerModels = new();
    public const int NumberOfCustomer = 100;

    [HttpPost]
    public async Task<IActionResult> Add(CustomerModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            return FromValidation(validationResult);
        }

        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(CustomerModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            return FromValidation(validationResult);
        }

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

    [HttpGet]
    public async Task<IActionResult> Genders(CancellationToken cancellationToken)
    {
        var response = await _service.GetGenders(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> GetByFilter(PageRequestWithCustomerFilter request, CancellationToken cancellationToken)
    {
        var response = await _service.GetByFilter(request, cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> BirthDayInWeek(CancellationToken cancellationToken)
    {
        var response = await _service.BirthDayInWeek(cancellationToken);
        return FromClientMessageResponse(response);
    }
}
