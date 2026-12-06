using System.ComponentModel.DataAnnotations;
using DesafioTCL.API.Enums;

namespace DesafioTCL.API.DTOs;

public class AlterarStatusTarefaDto
{
    [Required(ErrorMessage = "O status é obrigatório.")]
    [EnumDataType(typeof(StatusTarefa),
    ErrorMessage = "O status informado é inválido.")]
    public StatusTarefa Status { get; set; }
}