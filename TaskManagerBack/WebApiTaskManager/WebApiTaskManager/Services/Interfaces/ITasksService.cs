using WebApiTaskManager.DTOs;

namespace WebApiTaskManager.Services.Interfaces
{
    public interface ITasksService
    {
        Task<IEnumerable<TasksDTO>> GetAllAsync();
        Task<TasksDTO?> GetByIdAsync(long id);
        Task<TasksDTO?> CreateAsync(TasksCreateDTO taskDTO);
        Task<TasksDTO?> UpdateAsync(long id, TasksDTO taskDTO);
        Task<bool> DeleteAsync(long id);
    }
}
