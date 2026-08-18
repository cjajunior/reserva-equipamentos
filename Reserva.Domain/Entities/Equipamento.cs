using System.ComponentModel.DataAnnotations;

namespace Reserva.Domain.Entities;

public class Equipamento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do equipamento.")]
    [StringLength(120, ErrorMessage = "O nome do equipamento deve ter no máximo 120 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o tipo do equipamento.")]
    [StringLength(80, ErrorMessage = "O tipo do equipamento deve ter no máximo 80 caracteres.")]
    public string Tipo { get; set; } = string.Empty;

    public bool Disponivel { get; set; } = true;
}
