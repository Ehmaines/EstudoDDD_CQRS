using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.UseCases.Tarefas.Commands;
using TaskManager.Application.UseCases.Tarefas.Queries;

namespace TaskManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TarefasController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Cria uma nova Tarefa.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CriarTarefa(
            [FromBody] CriarTarefaCommand command)
        {
            try
            {
                var tarefaId = await _mediator.Send(command);
                
                return Created($"/api/tarefas/{tarefaId}", new { id = tarefaId });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Lista todas as Tarefas.
        /// </summary>
        [HttpGet] // HTTP GET /api/tarefas
        public async Task<IActionResult> ListarTarefas()
        {
            var query = new ListarTarefasQuery();
            var tarefas = await _mediator.Send(query);

            return Ok(tarefas);
        }
    }
}