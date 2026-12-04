using DesafioTCL.API.Models;

namespace DesafioTCL.API.Repositories
{
    public interface ITarefaRepository
    {
        Task<IEnumerable<Tarefa>> GetAllAsync();
        Task<Tarefa?> GetByIdAsync(int id);
        Task<Tarefa> AddAsync(Tarefa tarefa);
        Task<Tarefa?> UpdateAsync(Tarefa tarefa);
        Task<bool> DeleteAsync(int id);
    }
}