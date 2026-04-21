using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.CompanyServices;

namespace Timemula.WebApi.Controllers;

[Authorize]
public class CompanyController(ICompanyService service) : ApiControllerBase
{
    private readonly ICompanyService _service = service;

    [HttpPut]
    public async Task<IActionResult> UpdateSetupStep(StepUpdateModel stepUpdateModel, CancellationToken cancellationToken)
    {
        var response = await _service.UpdateSetupStep(stepUpdateModel.Step, cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> SetupStepList(CancellationToken cancellationToken)
    {
        var response = await _service.SetupStepList(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> CheckSetupStep(int step, CancellationToken cancellationToken)
    {
        var response = await _service.CheckSetupSteps(step, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
