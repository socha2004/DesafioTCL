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

    [HttpGet]
    public async Task<ActionResult<List<TarefaResponseDto>>> GetAll()
    {
        var tarefas = await _tarefaService.GetAllAsync();
        return Ok(tarefas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TarefaResponseDto>> GetById(int id)
    {
        var tarefa = await _tarefaService.GetByIdAsync(id);
        if (tarefa == null)
            return NotFound();

        return Ok(tarefa);
    }

    [HttpPost]
    public async Task<ActionResult<TarefaResponseDto>> Create(CreateTarefaDto dto)
    {
        var createdTarefa = await _tarefaService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = createdTarefa.Id }, createdTarefa);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TarefaResponseDto>> Update(int id, UpdateTarefaDto dto)
    {
        var tarefa = await _tarefaService.UpdateAsync(id, dto);
        if (tarefa == null)
            return NotFound();

        return Ok(tarefa);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _tarefaService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}