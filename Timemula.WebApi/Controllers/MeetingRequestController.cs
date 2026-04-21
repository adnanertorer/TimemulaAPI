using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.MeetingRequestServices;
using Timemula.WebApi.Extentions;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class MeetingRequestController(IMeetingRequestService service, IValidator<MeetingRequestModel> validator) : ApiControllerBase
{
    private readonly IMeetingRequestService _service = service;
    private readonly IValidator<MeetingRequestModel> _validator = validator;

    [HttpPost]
    public async Task<IActionResult> Add(MeetingRequestModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);

        }

        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(MeetingRequestModel resource, CancellationToken cancellationToken) 
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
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
    public async Task<IActionResult> SetDone(long id, CancellationToken cancellationToken)
    {
        var response = await _service.SetDone(id, cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    [HttpPost]
    public async Task<IActionResult> MeetingInWeek(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.MeetingInWeek(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
