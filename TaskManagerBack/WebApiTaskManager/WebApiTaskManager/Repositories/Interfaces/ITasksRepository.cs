using WebApiTaskManager.Models;

namespace WebApiTaskManager.Repositories.Interfaces
{
    public interface ITasksRepository
    {
        Task<IEnumerable<Tasks>> GetAllAsync();
        Task<Tasks?> GetByIdAsync(long id);
        Task<Tasks?> CreateAsync(Tasks task);
        Task<Tasks?> UpdateAsync(Tasks task);
        Task<bool> DeleteAsync(long id);
    }
}
