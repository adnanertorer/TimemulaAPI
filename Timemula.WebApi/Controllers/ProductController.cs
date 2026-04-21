using Adoroid.Core.Application.Requests;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.ProductServices;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class ProductController(IProductService service, IValidator<ProductModel> validator) : ApiControllerBase
{
    private readonly IProductService _service = service;

    [HttpPost, DisableRequestSizeLimit]
    public async Task<IActionResult> Add(ProductModel productModel, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(productModel, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _service.Add(productModel, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(ProductModel productModel, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(productModel, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _service.Update(productModel, cancellationToken);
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
