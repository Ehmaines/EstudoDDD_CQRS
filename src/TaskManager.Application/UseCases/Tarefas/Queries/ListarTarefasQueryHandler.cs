using MediatR;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;

namespace TaskManager.Application.UseCases.Tarefas.Queries
{
    public class ListarTarefasQueryHandler : IRequestHandler<ListarTarefasQuery, IEnumerable<TarefaDto>>
    {
        private readonly ITarefaReadModelRepository _readModelRepository;

        public ListarTarefasQueryHandler(ITarefaReadModelRepository readModelRepository)
        {
            _readModelRepository = readModelRepository;
        }

        public async Task<IEnumerable<TarefaDto>> Handle(
            ListarTarefasQuery request,
            CancellationToken cancellationToken)
        {
            return await _readModelRepository.GetAllAsync();
        }
    }
}
