using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.EducatorLessonCostServices;
using Timemula.Domain.Entities;
using Timemula.WebApi.Extentions;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class EducatorLessonCostController(IEducatorLessonCostService service, IValidator<EducatorCostModel> validator) : ApiControllerBase
{
    private readonly IEducatorLessonCostService _service = service;
    private readonly IValidator<EducatorCostModel> _validator = validator;

    [HttpPost]
    public async Task<IActionResult> Add(EducatorCostModel resource, CancellationToken cancellationToken)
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
    public async Task<IActionResult> Update(EducatorLessonCost resource, CancellationToken cancellationToken)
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
    public async Task<IActionResult> ListByFilter(PageRequestWithEducatorCostFilterRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.ListByFilter(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetByEducator(long id, CancellationToken cancellationToken)
    {
        var response = await _service.GetByEducator(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetProgramByEducator(long id, CancellationToken cancellationToken)
    {
        var response = await _service.GetProgramByEducator(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetDoneLessons(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.GetDoneLessons(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> GetDoneLessonsByEducator(PageRequestWithEducatorIdRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.GetDoneLessonsByEducator(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> EarningEducator(CancellationToken cancellationToken)
    {
        var response = await _service.EarningEducator(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> RemoveEducatorCost(long id, CancellationToken cancellationToken)
    {
        var response = await _service.EducatorCostRemove(id, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
