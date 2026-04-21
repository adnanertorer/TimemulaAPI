using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.SearchResourceServices;
using Timemula.WebApi.Extentions;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class SearchResourceController(ISearchResourceService service, IValidator<SearchResourceModel> validator) : ApiControllerBase
{
    private readonly ISearchResourceService _service = service;
    private readonly IValidator<SearchResourceModel> _validator = validator;

    [HttpPost]
    public async Task<IActionResult> Add(SearchResourceModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(ModelState);

            return BadRequest(validationResult);
        }

        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(SearchResourceModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(ModelState);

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
}
