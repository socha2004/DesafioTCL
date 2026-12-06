using System.ComponentModel.DataAnnotations;
using DesafioTCL.API.Enums;

namespace DesafioTCL.API.DTOs;

public class AlterarStatusTarefaDto
{
    [Required]
    public StatusTarefa Status { get; set; }
}