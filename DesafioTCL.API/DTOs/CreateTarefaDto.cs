using System.ComponentModel.DataAnnotations;

namespace DesafioTCL.API.DTOs;

public class CreateTarefaDto
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(150, ErrorMessage = "O título não pode exceder 150 caracteres.")]
    public string Titulo { get; set; } = string.Empty;
    [StringLength(500, ErrorMessage = "A descrição não pode exceder 500 caracteres.")]
    public string? Descricao { get; set; }
}
