using WebApiTaskManager.Models;
using WebApiTaskManager.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WebApiTaskManager.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly TaskManagerContext _context;

        public UsersRepository(TaskManagerContext context) 
        {
            _context = context;
        }

        public async Task<IEnumerable<Users>> GetAllAsync()
        {
            return await _context.Users.Where(u => u.Active == true).ToListAsync();
        }

        public async Task<Users?> GetByIdAsync(long id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.IdUser == id && u.Active == true);
        }

        public async Task<Users?> CreateAsync(Users user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<Users?> UpdateAsync(Users user)
        {
            var userUpdated = await _context.Users.FindAsync(user.IdUser);
            if (userUpdated == null || userUpdated.Active == false)
                return null;

            userUpdated.Username = user.Username;
            userUpdated.FirstName = user.FirstName;
            userUpdated.LastName = user.LastName;
            userUpdated.Email = user.Email;

            await _context.SaveChangesAsync();
            return userUpdated;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var userDeleted = await _context.Users.FindAsync(id);
            if (userDeleted == null)
                return false;

            // Borrado físico
            //_context.Users.Remove(userDeleted);

            userDeleted.Active = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
