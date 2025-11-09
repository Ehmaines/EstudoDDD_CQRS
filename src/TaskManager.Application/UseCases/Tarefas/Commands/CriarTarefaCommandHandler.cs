using MediatR;
using TaskManager.Domain.Aggregates;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases.Tarefas.Commands
{
    public class CriarTarefaCommandHandler : IRequestHandler<CriarTarefaCommand, Guid>
    {
        private readonly ITarefaRepository _tarefaRepository;

        public CriarTarefaCommandHandler(ITarefaRepository tarefaRepository)
        {
            _tarefaRepository = tarefaRepository;
        }

        public async Task<Guid> Handle(CriarTarefaCommand request, CancellationToken cancellationToken)
        {
            var novaTarefa = new Tarefa(
                Guid.NewGuid(),
                request.Titulo
            );

            if (request.Prazo.HasValue)
            {
                novaTarefa.DefinirPrazo(request.Prazo.Value);
            }

            await _tarefaRepository.AddAsync(novaTarefa);

            return novaTarefa.Id;
        }
    }
}
