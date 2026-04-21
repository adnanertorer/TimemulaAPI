using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.StaffServices;
using Timemula.WebApi.Extentions;
using Timemula.WebApi.Tools;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class StaffController(IStaffService service, IValidator<StaffModel> validator) : ApiControllerBase
{
    private readonly IStaffService _service = service;
    public readonly IValidator<StaffModel> _validator = validator;

    [HttpPost]
    public async Task<IActionResult> Add(StaffModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var isExistsResponse = await _service.IsExists(resource.Name, resource.Surname, cancellationToken);

        if(isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 1)
        {
            return BadRequest(new ValidationResult
            {
                Errors = new System.Collections.Generic.List<ValidationFailure>
                {
                  BussinesErrors.PersonIsAlreadyExists
                }
            });
        }

        if(isExistsResponse.Success == false && isExistsResponse.DynamicClass?.StatusInt == -1)
        {
            return BadRequest(isExistsResponse.ClientMessage);
        }

        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(StaffModel resource, CancellationToken cancellationToken)
    {
        var response = await _service.Update(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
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

    [HttpGet]
    public async Task<IActionResult> EducatorList(CancellationToken cancellationToken)
    {
        var response = await _service.EducatorList(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> EducatorStudents(EducatorSturdentsFilterResource resource, CancellationToken cancellationToken)
    {
        var response = await _service.EducatorStudents(resource.Id, resource.PackageId, resource.StartDate, resource.FinishDate, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
