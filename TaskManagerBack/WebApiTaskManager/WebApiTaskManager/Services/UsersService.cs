using WebApiTaskManager.DTOs;
using WebApiTaskManager.Models;
using WebApiTaskManager.Repositories.Interfaces;
using WebApiTaskManager.Services.Interfaces;

namespace WebApiTaskManager.Services
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepository _repository;

        public UsersService(IUsersRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<UsersDTO>> GetAllAsync()
        {
            var users = await _repository.GetAllAsync();
            return users.Select(u => new UsersDTO
            {
                IdUser = u.IdUser,
                Username = u.Username,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                CreateDate = u.CreateDate
            });
        }

        public async Task<UsersDTO?> GetByIdAsync(long id)
        {
            var u = await _repository.GetByIdAsync(id);
            if (u == null) return null;

            return new UsersDTO
            {
                IdUser = u.IdUser,
                Username = u.Username,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                CreateDate = u.CreateDate
            };
        }

        public async Task<UsersDTO?> CreateAsync(UsersCreateDTO userDTO)
        {
            var user = new Users
            {
                Username = userDTO.Username,
                FirstName = userDTO.FirstName,
                LastName = userDTO.LastName,
                Email = userDTO.Email,
                CreateDate = DateTime.Now,
                Active = true
            };

            var userCreated = await _repository.CreateAsync(user);
            if (userCreated == null)
                return null;

            return new UsersDTO
            {
                IdUser = userCreated.IdUser,
                Username = userCreated.Username,
                FirstName = userCreated.FirstName,
                LastName = userCreated.LastName,
                Email = userCreated.Email,
                CreateDate = userCreated.CreateDate
            };
        }

        public async Task<UsersDTO?> UpdateAsync(long id, UsersDTO userDTO)
        {
            var user = new Users
            {
                IdUser = id,
                Username = userDTO.Username,
                FirstName = userDTO.FirstName,
                LastName = userDTO.LastName,
                Email = userDTO.Email
            };

            var userUpdated = await _repository.UpdateAsync(user);
            if (userUpdated == null)
                return null;

            return new UsersDTO
            {
                IdUser = userUpdated.IdUser,
                Username = userUpdated.Username,
                FirstName = userUpdated.FirstName,
                LastName = userUpdated.LastName,
                Email = userUpdated.Email
            };
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
