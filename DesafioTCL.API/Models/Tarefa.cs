using DesafioTCL.API.Enums;

namespace DesafioTCL.API.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public DateTime DataCriacao { get; set; }
        public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;
    }
}