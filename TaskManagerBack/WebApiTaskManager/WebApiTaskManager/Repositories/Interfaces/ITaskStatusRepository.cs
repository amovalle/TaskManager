using WebApiTaskManager.Models;

namespace WebApiTaskManager.Repositories.Interfaces
{
    public interface ITaskStatusRepository
    {
        Task<IEnumerable<Models.TaskStatus>> GetAllAsync();

        Task<Models.TaskStatus?> GetByCodeAsync(string code);
    }
}
