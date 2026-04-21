using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.ArtPackagesServices;
using Timemula.WebApi.Extentions;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class ArtPackageController(IArtPackagesService service, IValidator<LessonPackageModel> validator,
    IValidator<ArtPackageResource> packageValidator) : ApiControllerBase
{
    private readonly IArtPackagesService _service = service;
    private readonly IValidator<LessonPackageModel> _validator = validator;
    private readonly IValidator<ArtPackageResource> _packageValidator = packageValidator;

    [HttpPost]
    public async Task<IActionResult> Add(LessonPackageModel resource, CancellationToken cancellationToken)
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
    public async Task<IActionResult> Update(ArtPackageResource resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _packageValidator.ValidateAsync(resource, cancellationToken);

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
    public async Task<IActionResult> List(GetArtPackageListRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.List(request, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByLesson(ListByLessonRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.ListByLesson(request, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListAll(PageRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.ListAll(request, cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    [HttpPost]
    public async Task<IActionResult> GetEarningPackage(PageRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.GetEarningPackage(request, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
