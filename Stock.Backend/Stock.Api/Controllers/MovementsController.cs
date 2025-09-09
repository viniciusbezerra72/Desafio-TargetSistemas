using Microsoft.AspNetCore.Mvc;
using Stock.Application.Movements;
using Stock.Domain.Entities;

namespace Stock.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovementsController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Movement>>> Get(
        [FromServices] ListMovementsHandler handler,
        [FromQuery] int? productCode,
        [FromQuery] string? text,
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        CancellationToken ct = default)
    {
        var result = await handler.Handle(new ListMovementsQuery(productCode, text, dateFrom, dateTo), ct);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post(
        [FromServices] CreateMovementHandler handler,
        [FromBody] CreateMovementCommand cmd,
        CancellationToken ct = default)
    {
        var id = await handler.Handle(cmd, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetById(Guid id) => Ok(new { id });

    [HttpPost("{id:guid}/reverse")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Reverse(
        [FromServices] ReverseMovementHandler handler,
        Guid id,
        CancellationToken ct = default)
    {
        await handler.Handle(new ReverseMovementCommand(id), ct);
        return Ok();
    }
}
