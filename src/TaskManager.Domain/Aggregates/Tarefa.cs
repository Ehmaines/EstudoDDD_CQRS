using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Domain.Events;

namespace TaskManager.Domain.Aggregates
{
    public class Tarefa
    {
        private readonly List<DomainEvent> _domainEvents = new List<DomainEvent>();
        public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }

        public Guid Id { get; private set; }

        public string Titulo { get; private set; }
        public string? Descricao { get; private set; }
        public DateTime DataDeCriacao { get; private set; }
        public DateTime? Prazo { get; private set; }
        public bool EstaConcluida { get; private set; }

        public Tarefa(Guid id, string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException("O título da tarefa não pode ser vazio.", nameof(titulo));
            }
            Id = id;
            Titulo = titulo;
            DataDeCriacao = DateTime.UtcNow;
            EstaConcluida = false;

            _domainEvents.Add(new TarefaCriadaEvent(Id, Titulo, EstaConcluida, DataDeCriacao));
        }

        /// <summary>
        /// Conclui a tarefa
        /// </summary>
        public void ConcluirTarefa()
        {
            if (EstaConcluida)
            {
                throw new InvalidOperationException("Esta tarefa já foi concluída.");
            }

            EstaConcluida = true;
            
            // TODO: Disparar um Domain Event 'TarefaConcluida' aqui
        }

        /// <summary>
        /// Define o prazo da tarefa
        /// </summary>
        public void DefinirPrazo(DateTime novoPrazo)
        {
            if (novoPrazo < DateTime.UtcNow)
            {
                throw new InvalidOperationException("O prazo não pode ser definido para uma data no passado.");
            }

            Prazo = novoPrazo;
        }
        
        /// <summary>
        /// Altera o título da tarefa
        /// </summary>
        public void AlterarTitulo(string novoTitulo)
        {
            if (string.IsNullOrWhiteSpace(novoTitulo))
            {
                throw new ArgumentException("O título da tarefa não pode ser vazio.", nameof(novoTitulo));
            }

            Titulo = novoTitulo;
        }
    }
}
