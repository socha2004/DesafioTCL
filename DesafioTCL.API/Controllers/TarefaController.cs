using Microsoft.AspNetCore.Mvc;
using DesafioTCL.API.Services;
using DesafioTCL.API.DTOs;

namespace DesafioTCL.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TarefaController : ControllerBase
{
    private readonly ITarefaService _tarefaService;

    public TarefaController(ITarefaService tarefaService)
    {
        _tarefaService = tarefaService;
    }

    /// <summary>
    /// Retorna todas as tarefas cadastradas.
    /// </summary>
    /// <returns>Lista de tarefas.</returns>
    /// <response code="200">Lista de tarefas retornada com sucesso.</response>
    [HttpGet]
    public async Task<ActionResult<List<TarefaResponseDto>>> GetAll()
    {
        var tarefas = await _tarefaService.GetAllAsync();
        return Ok(tarefas);
    }

    /// <summary>
    /// Busca uma tarefa pelo seu identificador.
    /// </summary>
    /// <param name="id">Identificador único da tarefa.</param>
    /// <returns>Dados da tarefa encontrada.</returns>
    /// <response code="404">Tarefa não encontrada.</response>
    /// <response code="200">Tarefa encontrada.</response>
    [HttpGet("{id}")]
    public async Task<ActionResult<TarefaResponseDto>> GetById(int id)
    {
        var tarefa = await _tarefaService.GetByIdAsync(id);
        if (tarefa == null)
            return NotFound();

        return Ok(tarefa);
    }

    /// <summary>
    /// Cadastra uma nova tarefa.
    /// </summary>
    /// <remarks>
    /// Uma nova tarefa é criada com status inicial Pendente.
    /// </remarks>
    /// <param name="dto">Dados necessários para cadastrar a tarefa.</param>
    /// <returns>Dados da tarefa cadastrada.</returns>
    /// <response code="201">Tarefa criada com sucesso.</response>
    [HttpPost]
    public async Task<ActionResult<TarefaResponseDto>> Create(CreateTarefaDto dto)
    {
        var createdTarefa = await _tarefaService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = createdTarefa.Id }, createdTarefa);
    }

    /// <summary>
    /// Atualiza os dados de uma tarefa existente.
    /// </summary>
    /// <param name="id">Identificador único da tarefa.</param>
    /// <param name="dto">Dados atualizados da tarefa.</param>
    /// <returns>Dados da tarefa atualizada.</returns>
    /// <response code="200">Tarefa atualizada com sucesso.</response>
    /// <response code="404">Tarefa não encontrada.</response>
    [HttpPut("{id}")]
    public async Task<ActionResult<TarefaResponseDto>> Update(int id, UpdateTarefaDto dto)
    {
        var tarefa = await _tarefaService.UpdateAsync(id, dto);
        if (tarefa == null)
            return NotFound();

        return Ok(tarefa);
    }

    /// <summary>
    /// Exclui uma tarefa pelo identificador.
    /// </summary>
    /// <param name="id">Identificador da tarefa.</param>
    /// <response code="204">Tarefa excluída com sucesso.</response>
    /// <response code="404">Tarefa não encontrada.</response>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _tarefaService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Atualiza somente o status de uma tarefa existente.
    /// </summary>
    /// <param name="id">Identificador único da tarefa.</param>
    /// <param name="dto">Status a ser atualizada.</param>
    /// <returns>Dados da tarefa atualizada.</returns>
    /// <response code="200">Tarefa atualizada com sucesso.</response>
    /// <response code="404">Tarefa não encontrada.</response>
    [HttpPatch("{id}/status")]
    public async Task<ActionResult<TarefaResponseDto>> UpdateStatus(int id, [FromBody] AlterarStatusTarefaDto dto)
    {
        var tarefa = await _tarefaService.UpdateStatusAsync(id, dto);
        if (tarefa == null)
            return NotFound();

        return Ok(tarefa);
    }
}