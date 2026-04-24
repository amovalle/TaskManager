using WebApiTaskManager.Models;
using WebApiTaskManager.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WebApiTaskManager.Repositories
{
    public class TasksRepository : ITasksRepository
    {
        private readonly TaskManagerContext _context;

        public TasksRepository(TaskManagerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tasks>> GetAllAsync()
        {
            return await _context.Tasks.Include(t => t.IdUserNavigation).Include(t => t.IdTaskStatusNavigation).Where(t => t.Active == true).ToListAsync();
        }

        public async Task<Tasks?> GetByIdAsync(long id)
        {
            return await _context.Tasks.Include(t => t.IdUserNavigation).Include(t => t.IdTaskStatusNavigation).FirstOrDefaultAsync(t => t.IdTask == id && t.Active == true);
        }

        public async Task<Tasks?> CreateAsync(Tasks task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<Tasks?> UpdateAsync(Tasks task)
        {
            var taskUpdated = await _context.Tasks.FindAsync(task.IdTask);
            if (taskUpdated == null || taskUpdated.Active == false)
                return null;

            taskUpdated.Title = task.Title;
            taskUpdated.Description = task.Description;
            taskUpdated.AdditionalData = task.AdditionalData;
            taskUpdated.IdUser = task.IdUser;
            taskUpdated.IdTaskStatus = task.IdTaskStatus;

            await _context.SaveChangesAsync();
            return taskUpdated;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var taskDeleted = await _context.Tasks.FindAsync(id);
            if (taskDeleted == null)
                return false;

            // Borrado físico
            //_context.Tasks.Remove(taskDeleted);

            taskDeleted.Active = false;
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
