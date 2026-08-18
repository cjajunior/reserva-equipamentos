using Microsoft.AspNetCore.Mvc;
using Reserva.Domain.Entities;
using Reserva.Infrastructure;

namespace Reserva.Api.Controllers;

[ApiController]
[Route("api/reservas")]
public class ReservaController : ControllerBase
{
    private readonly ReservaService _reservaService;

    public ReservaController(ReservaService reservaService)
    {
        _reservaService = reservaService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReservaEntity>>> Get()
    {
        return Ok(await _reservaService.ListarAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReservaEntity>> GetById(int id)
    {
        var reserva = await _reservaService.BuscarPorIdAsync(id);
        return reserva is null ? NotFound() : Ok(reserva);
    }

    [HttpPost]
    public async Task<ActionResult<ReservaEntity>> Post([FromBody] ReservaEntity reserva)
    {
        try
        {
            var reservaCriada = await _reservaService.AdicionarAsync(reserva);
            return CreatedAtAction(nameof(GetById), new { id = reservaCriada.Id }, reservaCriada);
        }
        catch (BusinessRuleException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Não foi possível criar a reserva.",
                detail: exception.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await _reservaService.RemoverAsync(id) ? NoContent() : NotFound();
    }
}
