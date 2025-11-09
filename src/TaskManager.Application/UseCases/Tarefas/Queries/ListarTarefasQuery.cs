using MediatR;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.UseCases.Tarefas.Queries
{
    public class ListarTarefasQuery : IRequest<IEnumerable<TarefaDto>>
    {

    }
}
