using Adoroid.Core.Application.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.RequestObjects;
using Timemula.Application.Services.Features.AccountingTransactionServices;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class AccountingTransactionController(IAccountingTransactionService service) : ApiControllerBase
{
    private readonly IAccountingTransactionService _service = service;

    [HttpPost]
    public async Task<IActionResult> Add(AccountingTransactionRequestModel resource, CancellationToken cancellationToken)
    {
        var response = await _service.Add(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> AdjustmentAccount(long id, CancellationToken cancellationToken)
    {
        var response = await _service.AdjustmentAccount(id, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> AddTemp(AccountingTransactionTempRequestModel resource, CancellationToken cancellationToken)
    {
        var response = await _service.AddTemp(resource, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPut]
    public async Task<IActionResult> Update(AccountingTransactionRequestModel resource, CancellationToken cancellationToken)
    {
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
        var response =  await _service.List(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> ListByCustomer(PageRequestWithCustomerId request, CancellationToken cancellationToken)
    {
        var response =  await _service.ListByCustomer(request, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetSales(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.GetSales(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetCustomerDeptDetail(int customerId, CancellationToken cancellationToken)
    {
        var response = await _service.GetCustomerDeptDetail(customerId, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public async Task<IActionResult> GetCustomerDepts(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.GetCustomerDepts(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetGeneralCustomerBalance(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.GetGeneralCustomerBalance(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetMyDepts(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.GetMyDepts(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
    [HttpPost]
    public async Task<IActionResult> GetByFilter(PageRequestWithFilterAccounting pageRequest, CancellationToken cancellationToken)
    {
        var response = await _service.GetByFilter(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpPost]
    public IActionResult GetCurrentDepts(PageRequest pageRequest, CancellationToken cancellationToken)
    {
        var response = _service.GetCustomerCurrentDepts(pageRequest, cancellationToken);
        return FromClientMessageResponse(response);
    }
    
    
    [HttpGet]
    public async Task<IActionResult> GetAccountsStatus(CancellationToken cancellationToken)
    {
        var response = await _service.AccountsStatus(cancellationToken);
        return FromClientMessageResponse(response);
    }
}
