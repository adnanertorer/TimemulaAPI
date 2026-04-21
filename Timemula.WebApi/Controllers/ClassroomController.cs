using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.ClassroomServices;
using Timemula.WebApi.Extentions;
using Timemula.WebApi.Tools;

namespace Timemula.WebApi.Controllers;


[Authorize]
public class ClassroomController(IClassroomService service, IValidator<ClassroomModel> classroomValidator) : ApiControllerBase
{
    private readonly IClassroomService _service = service;
    private readonly IValidator<ClassroomModel> _classroomValidator = classroomValidator;

    [HttpPost]
    public async Task<IActionResult> Add(ClassroomModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _classroomValidator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var isExistsResponse = await _service.IsExists(resource.ClassromName, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 1)
        {
            return BadRequest(new ValidationResult
            {
                Errors = 
                {
                  BussinesErrors.ClassroomIsAlreadyExists
                }
            });
        }

        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(ClassroomModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _classroomValidator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var isExistsResponse = await _service.IsExists(resource.Id, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
        {
            return BadRequest(new ValidationResult
            {
                Errors =
                {
                  BussinesErrors.ClassroomNotFound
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
                Errors =
                {
                  BussinesErrors.ClassroomNotFound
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
                Errors = 
                {
                  BussinesErrors.ClassroomNotFound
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
}
