using System.ComponentModel.DataAnnotations;
using DesafioTCL.API.Enums;

namespace DesafioTCL.API.DTOs;

public class UpdateTarefaDto
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    [EnumDataType(typeof(StatusTarefa))]
    public StatusTarefa Status { get; set; }
}