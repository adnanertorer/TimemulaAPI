using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.LessonEducatorServices;
using Timemula.WebApi.Extentions;
using Timemula.WebApi.Tools;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class LessonEducatorController(ILessonEducatorService service, IValidator<LessonEducatorModel> validator) : ApiControllerBase
{
    private readonly ILessonEducatorService _service = service;
    public readonly IValidator<LessonEducatorModel> _validator = validator;

    [HttpPost]
    public async Task<IActionResult> Add(LessonEducatorModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var isExistsResponse = await _service.IsExists(resource.LessonId, resource.StaffId, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 1)
        {
            return BadRequest(new ValidationResult
            {
                Errors = new System.Collections.Generic.List<ValidationFailure>
                {
                  BussinesErrors.LessonEducatorIsAlreadyExists
                }
            });
        }

        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(LessonEducatorModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var isExistsResponse = await _service.IsExists(resource.LessonId, resource.StaffId, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
        {
            return BadRequest(new ValidationResult
            {
                Errors = new System.Collections.Generic.List<ValidationFailure>
                {
                  BussinesErrors.LessonEducatorNotFound
                }
            });
        }


        var response = await _service.Update(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(long id, CancellationToken cancellationToken)
    {
        var isExistsResponse = await _service.IsExists(id, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
        {
            return BadRequest(new ValidationResult
            {
                Errors = new System.Collections.Generic.List<ValidationFailure>
                {
                  BussinesErrors.LessonEducatorNotFound
                }
            });
        }

        var response = await _service.GetDetail(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> Remove(long id, CancellationToken cancellationToken)
    {
        var isExistsResponse = await _service.IsExists(id, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
        {
            return BadRequest(new ValidationResult
            {
                Errors = new System.Collections.Generic.List<ValidationFailure>
                {
                  BussinesErrors.LessonEducatorNotFound
                }
            });
        }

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
    public async Task<IActionResult> ListByLesson(PageRequestWithLessonIdRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.ListGetByLesson(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetEducatorLessons(long educatorId, CancellationToken cancellationToken)
    {
        var response = await _service.GetEducatorLessons(educatorId, cancellationToken);
        return FromClientMessageResponse(response);
    }


    [HttpGet]
    public async Task<IActionResult> GetEducatorPackageSessions(string unicStrId, CancellationToken cancellationToken)
    {
        var response = await _service.GetEducatorPackageSessions(unicStrId, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
