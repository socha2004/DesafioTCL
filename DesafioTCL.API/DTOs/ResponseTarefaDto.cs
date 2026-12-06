using DesafioTCL.API.Enums;

namespace DesafioTCL.API.DTOs;

public class TarefaResponseDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public DateTime DataCriacao { get; set; }

    public StatusTarefa Status { get; set; }

    public string StatusDescricao => Status switch
    {
        StatusTarefa.Pendente => "Pendente",
        StatusTarefa.EmAndamento => "Em andamento",
        StatusTarefa.Concluida => "Concluido",
        _ => "Desconhecido"
    };
}