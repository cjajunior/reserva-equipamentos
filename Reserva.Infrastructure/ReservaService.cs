using Microsoft.EntityFrameworkCore;
using Reserva.Domain.Entities;
using Reserva.Infrastructure.Data;

namespace Reserva.Infrastructure;

public class ReservaService
{
    private readonly AppDbContext _context;

    public ReservaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ReservaEntity>> ListarAsync()
    {
        return await _context.Reservas
            .Include(r => r.Equipamento)
            .Include(r => r.Usuario)
            .AsNoTracking()
            .OrderByDescending(r => r.DataReserva)
            .ToListAsync();
    }

    public async Task<ReservaEntity?> BuscarPorIdAsync(int id)
    {
        return await _context.Reservas
            .Include(r => r.Equipamento)
            .Include(r => r.Usuario)
            .AsNoTracking()
            .SingleOrDefaultAsync(r => r.Id == id);
    }

    public async Task<ReservaEntity> AdicionarAsync(ReservaEntity reserva)
    {
        if (string.IsNullOrWhiteSpace(reserva.NomeUsuario))
        {
            throw new BusinessRuleException("Informe o nome de quem fará a reserva.");
        }

        if (reserva.DataReserva == default || reserva.DataReserva.Date < DateTime.Today)
        {
            throw new BusinessRuleException("A data da reserva deve ser hoje ou uma data futura.");
        }

        var equipamento = await _context.Equipamentos
            .SingleOrDefaultAsync(e => e.Id == reserva.EquipamentoId);

        if (equipamento is null)
        {
            throw new BusinessRuleException("O equipamento selecionado não existe.");
        }

        if (!equipamento.Disponivel)
        {
            throw new BusinessRuleException("O equipamento selecionado não está disponível.");
        }

        var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == reserva.UsuarioId);
        if (!usuarioExiste)
        {
            throw new BusinessRuleException("O usuário selecionado não existe.");
        }

        reserva.NomeUsuario = reserva.NomeUsuario.Trim();
        reserva.DataReserva = reserva.DataReserva.Date;
        reserva.Equipamento = null;
        reserva.Usuario = null;
        equipamento.Disponivel = false;

        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();

        reserva.Equipamento = equipamento;
        return reserva;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var reserva = await _context.Reservas
            .Include(r => r.Equipamento)
            .SingleOrDefaultAsync(r => r.Id == id);

        if (reserva is null)
        {
            return false;
        }

        _context.Reservas.Remove(reserva);
        reserva.Equipamento!.Disponivel = true;
        await _context.SaveChangesAsync();

        return true;
    }
}
