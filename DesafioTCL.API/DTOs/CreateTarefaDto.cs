using System.ComponentModel.DataAnnotations;

namespace DesafioTCL.API.DTOs;

public class CreateTarefaDto
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
}
