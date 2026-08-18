using Microsoft.EntityFrameworkCore;
using Reserva.Domain.Entities;
using Reserva.Infrastructure.Data;

namespace Reserva.Infrastructure;

public class EquipamentoService
{
    private readonly AppDbContext _context;

    public EquipamentoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Equipamento>> ListarAsync()
    {
        return await _context.Equipamentos
            .AsNoTracking()
            .OrderBy(e => e.Nome)
            .ThenBy(e => e.Tipo)
            .ToListAsync();
    }

    public async Task<Equipamento?> BuscarPorIdAsync(int id)
    {
        return await _context.Equipamentos
            .AsNoTracking()
            .SingleOrDefaultAsync(e => e.Id == id);
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var equipamento = await _context.Equipamentos.FindAsync(id);
        if (equipamento is null)
        {
            return false;
        }

        var temReservas = await _context.Reservas.AnyAsync(r => r.EquipamentoId == id);
        if (temReservas)
        {
            throw new BusinessRuleException("Este equipamento possui reservas e não pode ser removido.");
        }

        _context.Equipamentos.Remove(equipamento);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Equipamento> AdicionarAsync(Equipamento equipamento)
    {
        NormalizarEValidar(equipamento);
        _context.Equipamentos.Add(equipamento);
        await _context.SaveChangesAsync();
        return equipamento;
    }

    public async Task<Equipamento?> AtualizarAsync(Equipamento equipamento)
    {
        NormalizarEValidar(equipamento);

        var equipamentoExistente = await _context.Equipamentos.FindAsync(equipamento.Id);
        if (equipamentoExistente is null)
        {
            return null;
        }

        var possuiReserva = await _context.Reservas.AnyAsync(r => r.EquipamentoId == equipamento.Id);
        if (possuiReserva && equipamentoExistente.Disponivel != equipamento.Disponivel)
        {
            throw new BusinessRuleException("A disponibilidade não pode ser alterada enquanto houver uma reserva ativa.");
        }

        equipamentoExistente.Nome = equipamento.Nome;
        equipamentoExistente.Tipo = equipamento.Tipo;
        equipamentoExistente.Disponivel = equipamento.Disponivel;

        await _context.SaveChangesAsync();
        return equipamentoExistente;
    }

    public async Task<IReadOnlyList<Equipamento>> ListarDisponiveisAsync()
    {
        return await _context.Equipamentos
            .AsNoTracking()
            .Where(e => e.Disponivel)
            .OrderBy(e => e.Nome)
            .ThenBy(e => e.Tipo)
            .ToListAsync();
    }

    private static void NormalizarEValidar(Equipamento equipamento)
    {
        equipamento.Nome = equipamento.Nome?.Trim() ?? string.Empty;
        equipamento.Tipo = equipamento.Tipo?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(equipamento.Nome))
        {
            throw new BusinessRuleException("Informe o nome do equipamento.");
        }

        if (string.IsNullOrWhiteSpace(equipamento.Tipo))
        {
            throw new BusinessRuleException("Informe o tipo do equipamento.");
        }
    }
}
