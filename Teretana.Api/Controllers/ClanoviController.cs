using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Teretana.Application.Clanovi.Commands;
using Teretana.Application.Clanovi.Queries;

namespace Teretana.Api.Controllers;

[ApiController]
[Route("clanovi")]
public class ClanoviController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClanoviController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateClanCommand command, CancellationToken ct)
    {
        var id = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClanDto>> GetById(int id, CancellationToken ct)
    {
        var clan = await _mediator.Send(new GetClanQuery(id), ct);
        return clan is null ? NotFound() : Ok(clan);
    }
}