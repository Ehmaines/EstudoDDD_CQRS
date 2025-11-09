using TaskManager.Application.DTOs;

namespace TaskManager.Application.Interfaces
{
    public interface ITarefaReadModelRepository
    {
        /// <summary>
        /// Salva um DTO de tarefa no banco de leitura.
        /// </summary>
        Task SaveAsync(TarefaDto tarefa);

        /// <summary>
        /// Lista todas as tarefas do banco de leitura.
        /// </summary>
        Task<IEnumerable<TarefaDto>> GetAllAsync();
    }
}
