using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.DiseaseMainServices;
using Timemula.WebApi.Extentions;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class DiseaseMainController(IDiseaseMainService service, IValidator<DiseaseMainModel> validator,
    IValidator<DiseaseSubModel> _subValidator) : ApiControllerBase
{
    private readonly IDiseaseMainService _service = service;
    private readonly IValidator<DiseaseMainModel> _validator = validator;
    private readonly IValidator<DiseaseSubModel> _subValidator = _subValidator;


    [HttpPost]
    public async Task<IActionResult> Add(DiseaseMainModel resource, CancellationToken cancellationToken)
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

    [HttpPost]
    public async Task<IActionResult> AddSub(DiseaseSubModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _subValidator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(ModelState);

            return BadRequest(validationResult);
        }

        var response = await _service.AddSub(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(DiseaseMainModel resource, CancellationToken cancellationToken)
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

    [HttpPut]
    public async Task<IActionResult> UpdateSub(DiseaseSubModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _subValidator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(ModelState);

            return BadRequest(validationResult);
        }
        var response = await _service.UpdateSub(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(long id, CancellationToken cancellationToken)
    {
        var response = await _service.GetDetail(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> DetailSub(long id, CancellationToken cancellationToken)
    {
        var response = await _service.GetDetailSub(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> Remove(long id, CancellationToken cancellationToken)
    {
        var response = await _service.Remove(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> RemoveSub(long id, CancellationToken cancellationToken)
    {
        var response = await _service.RemoveSub(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var response = await _service.List(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> ListSub(long mainId, CancellationToken cancellationToken)
    {
        var response = await _service.ListSub(mainId, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
