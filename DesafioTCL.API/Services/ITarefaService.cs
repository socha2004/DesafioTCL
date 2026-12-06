using DesafioTCL.API.DTOs;

namespace DesafioTCL.API.Services;

public interface ITarefaService
{
    Task<List<TarefaResponseDto>> GetAllAsync();

    Task<TarefaResponseDto?> GetByIdAsync(int id);

    Task<TarefaResponseDto> CreateAsync(CreateTarefaDto dto);

    Task<TarefaResponseDto?> UpdateAsync(int id, UpdateTarefaDto dto);

    Task<bool> DeleteAsync(int id);

    Task<TarefaResponseDto?> UpdateStatusAsync(int id, AlterarStatusTarefaDto dto);
}