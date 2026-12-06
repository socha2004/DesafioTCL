using DesafioTCL.API.DTOs;
using DesafioTCL.API.Enums;
using DesafioTCL.API.Models;
using DesafioTCL.API.Repositories;

namespace DesafioTCL.API.Services;

public class TarefaService : ITarefaService
{
    private readonly ITarefaRepository _repository;

    public TarefaService(ITarefaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<TarefaResponseDto>> GetAllAsync()
    {
        var tarefas = await _repository.GetAllAsync();

        return tarefas.Select(MapToResponse).ToList();
    }

    public async Task<TarefaResponseDto?> GetByIdAsync(int id)
    {
        var tarefa = await _repository.GetByIdAsync(id);

        if (tarefa == null)
            return null;

        return MapToResponse(tarefa);
    }

    public async Task<TarefaResponseDto> CreateAsync(CreateTarefaDto dto)
    {
        var tarefa = new Tarefa
        {
            Titulo = dto.Titulo.Trim(),
            Descricao = dto.Descricao?.Trim(),
            DataCriacao = DateTime.UtcNow,
            Status = StatusTarefa.Pendente
        };

        await _repository.AddAsync(tarefa);

        return MapToResponse(tarefa);
    }

    public async Task<TarefaResponseDto?> UpdateAsync(int id, UpdateTarefaDto dto)
    {
        var tarefa = await _repository.GetByIdAsync(id);

        if (tarefa == null)
            return null;

        tarefa.Titulo = dto.Titulo.Trim();
        tarefa.Descricao = dto.Descricao?.Trim();
        tarefa.Status = dto.Status;

        await _repository.UpdateAsync(tarefa);

        return MapToResponse(tarefa);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tarefa = await _repository.GetByIdAsync(id);

        if (tarefa == null)
            return false;

        await _repository.DeleteAsync(id);

        return true;
    }

    public async Task<TarefaResponseDto?> UpdateStatusAsync(int id, AlterarStatusTarefaDto dto)
    {
        var tarefa = await _repository.GetByIdAsync(id);

        if (tarefa == null)
            return null;

        tarefa.Status = dto.Status;

        await _repository.UpdateAsync(tarefa);

        return MapToResponse(tarefa);
    }

    private static TarefaResponseDto MapToResponse(Tarefa tarefa)
    {
        return new TarefaResponseDto
        {
            Id = tarefa.Id,
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao,
            DataCriacao = tarefa.DataCriacao,
            Status = tarefa.Status
        };
    }
}