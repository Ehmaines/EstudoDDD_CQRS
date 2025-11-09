using MediatR;

namespace TaskManager.Domain.Events
{
    /// <summary>
    /// Classe base para todos os eventos de domínio.
    /// </summary>
    public abstract class DomainEvent : INotification
    {
        public DateTime DataOcorrencia { get; protected set; } = DateTime.UtcNow;
    }
}
