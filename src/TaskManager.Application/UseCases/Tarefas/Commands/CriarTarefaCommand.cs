using MediatR;

namespace TaskManager.Application.UseCases.Tarefas.Commands
{
    public class CriarTarefaCommand: IRequest<Guid>
    {
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public DateTime? Prazo { get; set; }
    }
}
