using MediatR;
using Microsoft.AspNetCore.Mvc;
using Teretana.Application.Auth;
using Teretana.Application.Auth.Commands;
using Microsoft.AspNetCore.Authorization;

namespace Teretana.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterCommand command, CancellationToken ct)
    {
        await _mediator.Send(command, ct);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResult>> Login(LoginCommand command, CancellationToken ct)
        => Ok(await _mediator.Send(command, ct));
}