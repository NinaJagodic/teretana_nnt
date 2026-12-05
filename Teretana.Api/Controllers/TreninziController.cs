using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Teretana.Application.Treninzi.Commands;

namespace Teretana.Api.Controllers;

public record PrijavaRequest(int ClanId);

[ApiController]
[Route("treninzi")]
public class TreninziController : ControllerBase
{
    private readonly IMediator _mediator;

    public TreninziController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateTreningCommand command, CancellationToken ct)
    {
        var id = await _mediator.Send(command, ct);
        return Created($"/treninzi/{id}", new { id });
    }

    [HttpPost("{id:int}/prijave")]
    [Authorize]
    public async Task<IActionResult> Prijavi(int id, PrijavaRequest request, CancellationToken ct)
    {
        await _mediator.Send(new PrijaviClanaCommand(id, request.ClanId), ct);
        return StatusCode(StatusCodes.Status201Created);
    }
}