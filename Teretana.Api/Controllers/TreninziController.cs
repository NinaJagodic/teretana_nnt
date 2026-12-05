using MediatR;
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
    public async Task<IActionResult> Create(CreateTreningCommand command, CancellationToken ct)
    {
        var id = await _mediator.Send(command, ct);
        return Created($"/treninzi/{id}", new { id });
    }

    [HttpPost("{id:int}/prijave")]
    public async Task<IActionResult> Prijavi(int id, PrijavaRequest request, CancellationToken ct)
    {
        await _mediator.Send(new PrijaviClanaCommand(id, request.ClanId), ct);
        return StatusCode(StatusCodes.Status201Created);
    }
}