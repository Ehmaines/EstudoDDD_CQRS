using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Aggregates;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public class TarefaRepository : ITarefaRepository
    {
        private readonly TaskManagerDbContext _context;
        private readonly IMediator _mediator;

        public TarefaRepository(TaskManagerDbContext context,  IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task AddAsync(Tarefa tarefa)
        {
            await _context.Tarefas.AddAsync(tarefa);

            await _context.SaveChangesAsync();

            foreach (var domainEvent in tarefa.DomainEvents)
            {
                await _mediator.Publish(domainEvent);
            }

            tarefa.ClearDomainEvents();
        }

        public async Task<Tarefa?> GetByIdAsync(Guid id)
        {
            return await _context.Tarefas.FindAsync(id);
        }

        public async Task UpdateAsync(Tarefa tarefa)
        {
            _context.Tarefas.Update(tarefa);

            await _context.SaveChangesAsync();

            foreach (var domainEvent in tarefa.DomainEvents)
            {
                await _mediator.Publish(domainEvent);
            }

            tarefa.ClearDomainEvents();
        }
    }
}
