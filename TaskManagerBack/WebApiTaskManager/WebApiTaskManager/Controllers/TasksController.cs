using WebApiTaskManager.DTOs;
using WebApiTaskManager.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApiTaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITasksService _tasksService;

        public TasksController(ITasksService tasksService)
        {
            _tasksService = tasksService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TasksDTO>>> GetAll(CancellationToken cancellationToken)
        {
            var tasks = await _tasksService.GetAllAsync();
            return Ok(tasks);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<TasksDTO>> GetById(long id, CancellationToken cancellationToken)
        {
            var task = await _tasksService.GetByIdAsync(id);
            if (task == null)
                return NotFound($"Tarea con id {id} no encontrada.");
            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TasksDTO>> Create([FromBody] TasksCreateDTO taskDTO, CancellationToken cancellationToken)
        {
            try
            {
                var task = await _tasksService.CreateAsync(taskDTO);
                if (task == null)
                    return NotFound($"No se pudo crear la tarea.");

                return CreatedAtAction(nameof(GetById), new { id = task.IdTask }, task);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] TasksDTO taskDTO, CancellationToken cancellationToken)
        {
            try
            {
                var task = await _tasksService.UpdateAsync(id, taskDTO);
                if (task == null)
                    return NotFound($"Tarea con id {id} no encontrada.");

                return Ok(task);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
        {
            var task = await _tasksService.DeleteAsync(id);
            if (!task)
                return NotFound($"Tarea con id {id} no encontrada o ya inactiva.");

            return NoContent();
        }
    }
}
