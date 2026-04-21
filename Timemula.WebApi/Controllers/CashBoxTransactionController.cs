using Adoroid.Core.Application.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.CashBoxTransactionServices;
using Timemula.Domain.Entities;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class CashBoxTransactionController(ICashBoxTransactionService service) : ApiControllerBase
{
    private readonly ICashBoxTransactionService _service = service;

    [HttpPost]
    public async Task<IActionResult> Add(CashBoxTransaction resource, CancellationToken cancellationToken)
    {
        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(CashBoxTransaction resource, CancellationToken cancellationToken)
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

    [HttpPost]
    public async Task<IActionResult> List(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.List(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GeneralReport(CancellationToken cancellationToken)
    {
        var response = await _service.CashBoxReportGeneral(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByFilter(CashBoxFilterWithPageRequest request, CancellationToken cancellationToken)
    {
        var response = await _service.ListByFilter(request, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> TransactionTypes(CancellationToken cancellationToken)
    {
        var response = await _service.TransactionTypes(cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    [HttpGet]
    public async Task<IActionResult> CashBoxReportGeneral(CancellationToken cancellationToken)
    {
        var response = await _service.CashBoxReportGeneral(cancellationToken);
        return FromClientMessageResponse(response);
    }
}
