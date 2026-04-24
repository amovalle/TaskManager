using WebApiTaskManager.DTOs;

namespace WebApiTaskManager.Services.Interfaces
{
    public interface IUsersService
    {
        Task<IEnumerable<UsersDTO>> GetAllAsync();
        Task<UsersDTO?> GetByIdAsync(long id);
        Task<UsersDTO?> CreateAsync(UsersCreateDTO userDTO);
        Task<UsersDTO?> UpdateAsync(long id, UsersDTO userDTO);
        Task<bool> DeleteAsync(long id);
    }
}
