using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.PackageClassroomServices;
using Timemula.WebApi.Extentions;
using Timemula.WebApi.Tools;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class PackageClassroomController(IPackageClassroomService service, IValidator<ClassroomForLessonModel> validator, IValidator<PackageClassroomModel> packageClassroomValidator) : ApiControllerBase
{
    private readonly IPackageClassroomService _service = service;
    private readonly IValidator<ClassroomForLessonModel> _validator = validator;
    private readonly IValidator<PackageClassroomModel> _packageClassroomValidator = packageClassroomValidator;

    [HttpPost]
    public async Task<IActionResult> Add(PackageClassroomModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _packageClassroomValidator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var isExistsResponse = await _service.IsExists(resource.LessonId, resource.ClassroomId, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 1)
        {
            return BadRequest(new ValidationResult
            {
                Errors = new System.Collections.Generic.List<ValidationFailure>
                    {
                      BussinesErrors.PackageClassroomIsAlreadyExists
                    }
            });
        }

        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> AddSetup(ClassroomForLessonModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var response = await _service.AddSetup(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(PackageClassroomModel resource, CancellationToken cancellationToken)
    {
        var isExistsResponse = await _service.IsExists(resource.Id, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
        {
            return BadRequest(new ValidationResult
            {
                Errors = new System.Collections.Generic.List<ValidationFailure>
                    {
                      BussinesErrors.PackageClassroomNotFound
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
                      BussinesErrors.PackageClassroomNotFound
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
                      BussinesErrors.PackageClassroomNotFound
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
