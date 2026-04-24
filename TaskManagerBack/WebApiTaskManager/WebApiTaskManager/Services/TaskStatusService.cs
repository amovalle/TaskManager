using WebApiTaskManager.DTOs;
using WebApiTaskManager.Repositories.Interfaces;
using WebApiTaskManager.Services.Interfaces;

namespace WebApiTaskManager.Services
{
    public class TaskStatusService : ITaskStatusService
    {
        private readonly ITaskStatusRepository _repository;

        public TaskStatusService(ITaskStatusRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TaskStatusDTO>> GetAllAsync()
        {
            var taskStatus = await _repository.GetAllAsync();
            return taskStatus.Select(ts => new TaskStatusDTO
            {
                IdTaskStatus = ts.IdTaskStatus,
                Code = ts.Code,
                Description = ts.Description
            });
        }
    }
}
