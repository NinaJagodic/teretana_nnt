using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Teretana.Application.Exceptions;

namespace Teretana.Api.ExceptionHandling;

public class AuthenticationFailedExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not AuthenticationFailedException ex) return false;

        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Title = "Prijava nije uspela",
            Detail = ex.Message,
            Status = StatusCodes.Status401Unauthorized
        }, ct);
        return true;
    }
}