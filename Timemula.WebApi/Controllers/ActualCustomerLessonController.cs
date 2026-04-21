using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.ActualCustomerLessonServices;
using Timemula.Domain.BusinessDtos;
using Timemula.Domain.Entities;
using Timemula.WebApi.Extentions;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class ActualCustomerLessonController : ApiControllerBase
{
    private readonly IActualCustomerLessonService _service;
    private readonly IValidator<SellPackageCriteria> _sellPackageCriteriaValidator;

    public ActualCustomerLessonController(IActualCustomerLessonService service, IValidator<SellPackageCriteria> sellPackageCriteriaValidator)
    {
        _service = service;
        _sellPackageCriteriaValidator = sellPackageCriteriaValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Add(ActualForMoveResource resource, CancellationToken cancellationToken)
    {
        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(ActualCustomerLesson resource, CancellationToken cancellationToken)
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
    public async Task<IActionResult> Remove(int id, CancellationToken cancellationToken)
    {
        var response = await _service.Remove(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var response = await _service.List(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByPackage(GetListByPackageRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.ListByPackage(request, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByFilter(FilterResource resource, CancellationToken cancellationToken)
    {
        var response = await _service.ListByFilter(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> SetApproveLesson(long id, CancellationToken cancellationToken)
    {
        var response = await _service.SetApproveLesson(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByFilterMultiTime(SellPackageCriteria resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _sellPackageCriteriaValidator.ValidateAsync(resource);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(ModelState);

            return BadRequest(validationResult);
        }
        var response = await _service.ListByFilterMultiTime(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByFilterMultiTimeForAdd(SellPackageCriteria resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _sellPackageCriteriaValidator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(ModelState);

            return BadRequest(validationResult);
        }

        var response = await _service.ListByFilterMultiTimeForAdd(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ApprovedLessonsByEducator(ApprovedLessonsByEducatorRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.ApprovedLessonsByEducator(request, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> CancelLesson(int id, CancellationToken cancellationToken)
    {
        var response = await _service.CancelLesson(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> GetLessonMains(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.GetLessonMains(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetStudentCountInToDay(CancellationToken cancellationToken)
    {
        var response = await _service.GetStudentCountInToDay(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> DaysBeforeEnd(CancellationToken cancellationToken)
    {
        var response = await _service.DaysBeforeEnd(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> SaledPackage(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.SaledPackages(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
     
    [HttpPost]
    public async Task<IActionResult> GetCurrentLessonSummary(GetCurrentLessonSummaryRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.GetCurrentLessonSummary(request, cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    [HttpPost]
    public async Task<IActionResult> GetActiveLessons(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.GetActiveLessons(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> LessonsInWeek(CancellationToken cancellationToken)
    {
        var response = await _service.LessonsInWeek(cancellationToken);
        return FromClientMessageResponse(response);
    }
}
