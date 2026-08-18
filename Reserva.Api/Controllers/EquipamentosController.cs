using Microsoft.AspNetCore.Mvc;
using Reserva.Domain.Entities;
using Reserva.Infrastructure;

namespace Reserva.Api.Controllers;

[ApiController]
[Route("api/equipamentos")]
public class EquipamentosController : ControllerBase
{
    private readonly EquipamentoService _equipamentoService;

    public EquipamentosController(EquipamentoService equipamentoService)
    {
        _equipamentoService = equipamentoService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Equipamento>>> Get()
    {
        return Ok(await _equipamentoService.ListarAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Equipamento>> GetById(int id)
    {
        var equipamento = await _equipamentoService.BuscarPorIdAsync(id);
        return equipamento is null ? NotFound() : Ok(equipamento);
    }

    [HttpPost]
    public async Task<ActionResult<Equipamento>> Post([FromBody] Equipamento equipamento)
    {
        try
        {
            var equipamentoCriado = await _equipamentoService.AdicionarAsync(equipamento);
            return CreatedAtAction(nameof(GetById), new { id = equipamentoCriado.Id }, equipamentoCriado);
        }
        catch (BusinessRuleException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Não foi possível cadastrar o equipamento.",
                detail: exception.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Equipamento>> Put(int id, [FromBody] Equipamento equipamento)
    {
        if (id != equipamento.Id)
        {
            return BadRequest("O identificador da rota não corresponde ao equipamento informado.");
        }

        try
        {
            var equipamentoAtualizado = await _equipamentoService.AtualizarAsync(equipamento);
            return equipamentoAtualizado is null ? NotFound() : Ok(equipamentoAtualizado);
        }
        catch (BusinessRuleException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Não foi possível atualizar o equipamento.",
                detail: exception.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            return await _equipamentoService.RemoverAsync(id) ? NoContent() : NotFound();
        }
        catch (BusinessRuleException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Não foi possível remover o equipamento.",
                detail: exception.Message);
        }
    }
}
