using MediatR;
using TaskManager.Application.DTOs; // 1. Precisa do DTO
using TaskManager.Application.Interfaces; // 2. Precisa do Repositório de Leitura
using TaskManager.Domain.Events; // 3. Precisa do Evento

namespace TaskManager.Application.UseCases.Tarefas.EventHandlers
{
    public class SincronizarReadModelTarefaCriadaHandler
            : INotificationHandler<TarefaCriadaEvent>
    {
        private readonly ITarefaReadModelRepository _readModelRepository;

        public SincronizarReadModelTarefaCriadaHandler(ITarefaReadModelRepository readModelRepository)
        {
            _readModelRepository = readModelRepository;
        }

        public async Task Handle(TarefaCriadaEvent notification, CancellationToken cancellationToken)
        {
            var tarefaDto = new TarefaDto
            {
                Id = notification.TarefaId,
                Titulo = notification.Titulo,
                EstaConcluida = notification.EstaConcluida,
                DataDeCriacao = notification.DataDeCriacao,
                Prazo = null // O prazo ainda não foi definido neste evento
            };

            await _readModelRepository.SaveAsync(tarefaDto);
        }
    }
}
