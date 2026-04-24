using WebApiTaskManager.DTOs;

namespace WebApiTaskManager.Services.Interfaces
{
    public interface ITaskStatusService
    {
        Task<IEnumerable<TaskStatusDTO>> GetAllAsync();
    }
}
