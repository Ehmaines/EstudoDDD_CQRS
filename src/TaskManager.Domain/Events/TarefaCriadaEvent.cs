using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Domain.Events
{
    public class TarefaCriadaEvent : DomainEvent
    {
        public Guid TarefaId { get; }
        public string Titulo { get; }
        public bool EstaConcluida { get; }
        public DateTime DataDeCriacao { get; }

        public TarefaCriadaEvent(Guid tarefaId, string titulo, bool estaConcluida, DateTime dataDeCriacao)
        {
            TarefaId = tarefaId;
            Titulo = titulo;
            EstaConcluida = estaConcluida;
            DataDeCriacao = dataDeCriacao;
        }
    }
}
