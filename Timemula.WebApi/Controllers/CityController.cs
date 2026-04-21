using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Services.Features.CityServices;
using Timemula.Application.Services.Features.DistrictServices;

namespace Timemula.WebApi.Controllers;

[AllowAnonymous]
public class CityController(ICityService cityService, IDistrictService districtService) : ApiControllerBase
{
    private readonly ICityService cityService = cityService;
    private readonly IDistrictService _districtService = districtService;

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var response = await cityService.List(cancellationToken);
        return FromClientMessageResponse(response);
    }

    [HttpGet]
    public async Task<IActionResult> Districts(int cityId, CancellationToken cancellationToken)
    {
        var response = await _districtService.List(cityId, cancellationToken);
        return FromClientMessageResponse(response);
    }
}
