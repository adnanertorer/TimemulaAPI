using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Timemula.WebApi.Extentions;

namespace Timemula.WebApi.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/[controller]/[action]")]
[ApiConventionType(typeof(DefaultApiConventions))]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult FromResponse<T>(T response) =>
        IsSuccessResponse(response) ? Ok(response) : BadRequest(response);

    protected IActionResult FromClientMessageResponse<T>(T response) =>
        IsSuccessResponse(response)
            ? Ok(response)
            : BadRequest(GetClientMessage(response) ?? response);

    protected IActionResult FromValidation(ValidationResult validationResult)
    {
        validationResult.AddToModelState(ModelState);
        return BadRequest(validationResult);
    }

    private static bool IsSuccessResponse<T>(T response)
    {
        var successProperty = response?.GetType().GetProperty("Success");
        return successProperty?.GetValue(response) as bool? == true;
    }

    private static object? GetClientMessage<T>(T response)
    {
        var clientMessageProperty = response?.GetType().GetProperty("ClientMessage");
        return clientMessageProperty?.GetValue(response);
    }
}
