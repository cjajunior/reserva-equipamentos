using System.ComponentModel.DataAnnotations;

namespace Reserva.Domain.Entities;

public class ReservaEntity
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome de quem fará a reserva.")]
    [StringLength(120, ErrorMessage = "O nome deve ter no máximo 120 caracteres.")]
    public string NomeUsuario { get; set; } = string.Empty;

    public DateTime DataReserva { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um equipamento.")]
    public int EquipamentoId { get; set; }
    public Equipamento? Equipamento { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe um usuário válido.")]
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
