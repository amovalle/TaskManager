using WebApiTaskManager.Models;
using WebApiTaskManager.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace WebApiTaskManager.Repositories
{
    public class TaskStatusRepository : ITaskStatusRepository
    {
        private readonly TaskManagerContext _context;

        public TaskStatusRepository(TaskManagerContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Models.TaskStatus>> GetAllAsync()
        {
            return await _context.TaskStatus.Where(ts => ts.Active).OrderBy(ts => ts.IdTaskStatus).ToListAsync();
        }

        public async Task<Models.TaskStatus?> GetByCodeAsync(string code)
        {
            return await _context.TaskStatus
                .FirstOrDefaultAsync(s => s.Code == code && s.Active);
        }
    }
}
