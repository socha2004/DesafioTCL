using System.Text.Json.Serialization;

namespace DesafioTCL.API.Enums;

public enum StatusTarefa
{
    [JsonStringEnumMemberName("Pendente")]
    Pendente,

    [JsonStringEnumMemberName("Em Andamento")]
    EmAndamento,

    [JsonStringEnumMemberName("Concluido")]
    Concluida
}