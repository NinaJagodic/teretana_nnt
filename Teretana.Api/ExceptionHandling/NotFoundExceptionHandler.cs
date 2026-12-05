using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Teretana.Application.Exceptions;

namespace Teretana.Api.ExceptionHandling;

public class NotFoundExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not NotFoundException ex) return false;

        context.Response.StatusCode = StatusCodes.Status404NotFound;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Title = "Resurs nije pronađen",
            Detail = ex.Message,
            Status = StatusCodes.Status404NotFound
        }, ct);
        return true;
    }
}