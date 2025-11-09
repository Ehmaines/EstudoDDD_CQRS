using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.Application.DTOs
{
    public class TarefaDto
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public DateTime DataDeCriacao { get; set; }
        public DateTime? Prazo { get; set; }
        public bool EstaConcluida { get; set; }
    }
}
