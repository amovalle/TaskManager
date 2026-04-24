using WebApiTaskManager.Models;

namespace WebApiTaskManager.Repositories.Interfaces
{
    public interface IUsersRepository
    {
        Task<IEnumerable<Users>> GetAllAsync();
        Task<Users?> GetByIdAsync(long id);
        Task<Users?> CreateAsync(Users user);
        Task<Users?> UpdateAsync(Users user);
        Task<bool> DeleteAsync(long id);
    }
}
