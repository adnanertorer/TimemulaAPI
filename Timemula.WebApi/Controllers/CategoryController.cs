using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Services.Features.CategoryServices;
using Timemula.WebApi.Domain.Resources;
using Timemula.WebApi.Extentions;
using Timemula.WebApi.Tools;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class CategoryController(ICategoryService service, IValidator<CategoryModel> validator) : ApiControllerBase
{
    private readonly ICategoryService _service = service;
    private readonly IValidator<CategoryModel> _validator = validator;

    [HttpPost]
    public async Task<IActionResult> Add(CategoryModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(this.ModelState);

            return BadRequest(validationResult);
        }

        var isExistsResponse = await _service.IsExists(resource.CategoryName, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 1)
        {
            return BadRequest(new ValidationResult
            {
                Errors =
                [
                  BussinesErrors.CategoryIsAlreadyExists
                ]
            });
        }

        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(CategoryModel resource, CancellationToken cancellationToken)
    {
        var isExistsResponse = await _service.IsExists(resource.Id, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
        {
            return BadRequest(new ValidationResult
            {
                Errors =
                [
                  BussinesErrors.CategoryNotFound
                ]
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
                  BussinesErrors.CategoryNotFound
                }
            });
        }

        var response = await _service.GetDetail(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Remove(long id, CancellationToken cancellationToken)
    {
        var isExistsResponse = await _service.IsExists(id, cancellationToken);

        if (isExistsResponse.Success && isExistsResponse.DynamicClass?.StatusInt == 0)
        {
            return BadRequest(new ValidationResult
            {
                Errors = 
                {
                  BussinesErrors.CategoryNotFound
                }
            });
        }

        var response = await _service.Remove(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var response = await _service.List(cancellationToken);
        return FromClientMessageResponse(response);
    }
}
