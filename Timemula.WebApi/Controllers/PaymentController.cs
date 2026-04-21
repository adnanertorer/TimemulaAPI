using Adoroid.Core.Application.Requests;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.PaymentServices;
namespace Timemula.WebApi.Controllers;

[Authorize]
public class PaymentController(IPaymentService service, IValidator<PaymentModel> validator) : ApiControllerBase
{
    private readonly IPaymentService _service = service;
    private readonly IValidator<PaymentModel> _validator = validator;

    [HttpPost]
    public async Task<IActionResult> Add(PaymentModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            return FromValidation(validationResult);
        }

        var response = await _service.Add(resource, cancellationToken);
        return FromResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(PaymentModel resource, CancellationToken cancellationToken)
    {
        ValidationResult validationResult = await _validator.ValidateAsync(resource, cancellationToken);

        if (!validationResult.IsValid)
        {
            return FromValidation(validationResult);
        }

        var response = await _service.Update(resource, cancellationToken);
        return FromResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(long id, CancellationToken cancellationToken)
    {
        var response = await _service.GetDetail(id, cancellationToken);
        return FromResponse(response);
    }

    [HttpDelete]
    public async Task<IActionResult> Remove(long id, CancellationToken cancellationToken)
    {
        var response = await _service.Remove(id, cancellationToken);
        return FromResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> List(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.List(pageRequest, cancellationToken);
        return FromResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByFilter(PageRequestWithPaymentFilterRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.ListByFilter(pageRequest, cancellationToken);
        return FromResponse(response);
    }
}
