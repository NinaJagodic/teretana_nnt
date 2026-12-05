using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Teretana.Application.Exceptions;

namespace Teretana.Api.ExceptionHandling;

public class ConflictExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not ConflictException ex) return false;

        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Title = "Konflikt",
            Detail = ex.Message,
            Status = StatusCodes.Status409Conflict
        }, ct);
        return true;
    }
}