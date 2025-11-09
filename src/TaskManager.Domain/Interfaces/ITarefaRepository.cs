using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Aggregates;

namespace TaskManager.Domain.Interfaces
{
    public interface ITarefaRepository
    {
        /// <summary>
        /// Busca uma Tarefa pelo seu ID.
        /// </summary>
        Task<Tarefa?> GetByIdAsync(Guid id);

        /// <summary>
        /// Adiciona uma nova Tarefa ao banco.
        /// </summary>
        Task AddAsync(Tarefa tarefa);

        /// <summary>
        /// Atualiza uma Tarefa existente no banco.
        /// </summary>
        Task UpdateAsync(Tarefa tarefa);
    }
}
