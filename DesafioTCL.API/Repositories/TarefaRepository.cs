using DesafioTCL.API.Data;
using DesafioTCL.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DesafioTCL.API.Repositories
{
    public class TarefaRepository : ITarefaRepository
    {
        private readonly AppDbContext _context;

        public TarefaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tarefa>> GetAllAsync()
        {
            return await _context.Tarefas.ToListAsync();
        }

        public async Task<Tarefa?> GetByIdAsync(int id)
        {
            return await _context.Tarefas.FindAsync(id);
        }

        public async Task<Tarefa> AddAsync(Tarefa tarefa)
        {
            _context.Tarefas.Add(tarefa);
            await _context.SaveChangesAsync();
            return tarefa;
        }

        public async Task<Tarefa?> UpdateAsync(Tarefa tarefa)
        {
            var existingTarefa = await _context.Tarefas.FindAsync(tarefa.Id);
            if (existingTarefa == null)
            {
                return null;
            }

            existingTarefa.Titulo = tarefa.Titulo;
            existingTarefa.Descricao = tarefa.Descricao;
            existingTarefa.DataCriacao = tarefa.DataCriacao;
            existingTarefa.Status = tarefa.Status;

            await _context.SaveChangesAsync();
            return existingTarefa;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa == null)
            {
                return false;
            }

            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}