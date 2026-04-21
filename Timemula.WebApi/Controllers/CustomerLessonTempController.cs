using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.CustomerLessonTempServices;
using Timemula.Domain.Entities;
using Timemula.WebApi.Extentions;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class CustomerLessonTempController(ICustomerLessonTempService service, IValidator<CustomerLessonsTempModel> validator) : ApiControllerBase
{
    private readonly IValidator<CustomerLessonsTempModel> _validator = validator;

    [HttpPost]
    public async Task<IActionResult> Add(CustomerLessonsTempModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var response = await service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> AddCustomerDay(CustomerDay resource, CancellationToken cancellationToken)
    {
        var response = await service.AddCustomerDay(resource, cancellationToken);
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
    public async Task<IActionResult> AddRange(List<CustomerLessonsTempModel> resource, CancellationToken cancellationToken)
    {
        var response = await service.AddRange(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

}
