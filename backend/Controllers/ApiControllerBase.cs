using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using ProLink.Application.DTOs.Common;

namespace ProLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected string UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    protected string UserIpAddress => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

    protected ActionResult<ApiResponse<T>> OkResponse<T>(T data, string? message = null)
    {
        return Ok(ApiResponse<T>.Ok(data, message));
    }

    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(string actionName, object? routeValues, T data, string? message = null)
    {
        return CreatedAtAction(actionName, routeValues, ApiResponse<T>.Ok(data, message));
    }

    protected ActionResult<ApiResponse<object>> FailResponse(string message, IEnumerable<string>? errors = null, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
    {
        var response = ApiResponse<object>.Fail(message, errors);
        return new ObjectResult(response) { StatusCode = (int)statusCode };
    }
}
