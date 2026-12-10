using System.Security.Claims;
using Application.Core;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ShelterProjectsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BaseApiController : ControllerBase
{
    private IMediator? _mediator;

    protected IMediator Mediator =>
        _mediator ??= HttpContext.RequestServices.GetService<IMediator>()
            ?? throw new InvalidOperationException("IMediator service is unavailable");

    protected string? GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);

    protected ActionResult HandleResult<T>(Result<T> result)
    {
        if (!result.IsSuccess)
        {
            return result.Code switch
            {
                400 => BadRequest(result.Error),
                401 => Unauthorized(result.Error),
                403 => Forbid(),
                404 => NotFound(result.Error),
                _ => StatusCode(result.Code > 0 ? result.Code : 500, result.Error)
            };
        }

        if (result.Value == null) return NotFound();

        return Ok(result.Value);
    }
}