using WebApiTaskManager.DTOs;
using WebApiTaskManager.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApiTaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskStatusController : ControllerBase
    {
        private readonly ITaskStatusService _taskStatusService;

        public TaskStatusController(ITaskStatusService taskStatusService)
        {
            _taskStatusService = taskStatusService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskStatusDTO>>> GetAll(CancellationToken cancellationToken)
        {
            var taskStatus = await _taskStatusService.GetAllAsync();
            return Ok(taskStatus);
        }
    }
}
