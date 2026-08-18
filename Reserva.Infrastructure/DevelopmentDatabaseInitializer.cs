using Microsoft.EntityFrameworkCore;
using Reserva.Domain.Entities;
using Reserva.Infrastructure.Data;

namespace Reserva.Infrastructure;

public static class DevelopmentDatabaseInitializer
{
    public static async Task EnsureCreatedAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Usuarios.AnyAsync())
        {
            return;
        }

        context.Usuarios.Add(new Usuario
        {
            Id = 1,
            Nome = "Administrador",
            Email = "admin@local",
            Role = "Administrador"
        });
        await context.SaveChangesAsync();
    }
}
