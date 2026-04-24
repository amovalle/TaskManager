using WebApiTaskManager.DTOs;
using WebApiTaskManager.Models;
using WebApiTaskManager.Repositories;
using WebApiTaskManager.Repositories.Interfaces;
using WebApiTaskManager.Services.Interfaces;
using System.Text.Json;

namespace WebApiTaskManager.Services
{
    public class TasksService : ITasksService
    {
        private readonly ITasksRepository _repository;
        private readonly ITaskStatusRepository _statusRepository;

        public TasksService(ITasksRepository repository, ITaskStatusRepository statusRepository)
        {
            _repository = repository;
            _statusRepository = statusRepository;
        }

        public async Task<IEnumerable<TasksDTO>> GetAllAsync()
        {
            var tasks = await _repository.GetAllAsync();
            return tasks.Select(t => new TasksDTO
            {
                IdTask = t.IdTask,
                Title = t.Title,
                Description = t.Description,
                AdditionalData = t.AdditionalData,
                IdUser = t.IdUser,
                Username = t.IdUserNavigation.Username,
                IdTaskStatus = t.IdTaskStatus,
                StatusCode = t.IdTaskStatusNavigation.Code,
                StatusDescription = t.IdTaskStatusNavigation.Description,
                CreateDate = t.CreateDate
            });
        }

        public async Task<TasksDTO?> GetByIdAsync(long id)
        {
            var t = await _repository.GetByIdAsync(id);
            if (t == null) return null;

            return new TasksDTO
            {
                IdTask = t.IdTask,
                Title = t.Title,
                Description = t.Description,
                AdditionalData = t.AdditionalData,
                IdUser = t.IdUser,
                Username = t.IdUserNavigation.Username,
                IdTaskStatus = t.IdTaskStatus,
                StatusCode = t.IdTaskStatusNavigation.Code,
                StatusDescription = t.IdTaskStatusNavigation.Description,
                CreateDate = t.CreateDate
            };
        }

        public async Task<TasksDTO?> CreateAsync(TasksCreateDTO taskDTO)
        {
            ValidateJson(taskDTO.AdditionalData);

            var pendingStatus = await _statusRepository.GetByCodeAsync("Pending");

            if (pendingStatus == null)
                throw new Exception("Estado de tarea 'Pending' no configurado");

            var task = new Tasks
            {
                Title = taskDTO.Title,
                Description = taskDTO.Description,
                AdditionalData = taskDTO.AdditionalData,
                IdUser = taskDTO.IdUser,
                IdTaskStatus = pendingStatus.IdTaskStatus,
                CreateDate = DateTime.Now,
                Active = true
            };

            var taskCreated = await _repository.CreateAsync(task);

            if (taskCreated == null)
                return null;

            return new TasksDTO
            {
                IdTask = taskCreated.IdTask,
                Title = taskCreated.Title,
                Description = taskCreated.Description,
                AdditionalData = taskCreated.AdditionalData,
                IdUser = taskCreated.IdUser,
                IdTaskStatus = taskCreated.IdTaskStatus,
                CreateDate = taskCreated.CreateDate
            };
        }

        public async Task<TasksDTO?> UpdateAsync(long id, TasksDTO taskDTO)
        {
            ValidateJson(taskDTO.AdditionalData);

            var task = await _repository.GetByIdAsync(id);
            if (task == null)
                return null;

            var currentStatus = task.IdTaskStatusNavigation.Code;
            var status = await _statusRepository.GetAllAsync();

            var newStatus = status.FirstOrDefault(s => s.IdTaskStatus == taskDTO.IdTaskStatus)?.Code;

            if (currentStatus == "Pending" && newStatus == "Done")
                throw new Exception("No se puede pasar de estado pendiente a terminado directamente.");

            task.Title = taskDTO.Title;
            task.Description = taskDTO.Description;
            task.AdditionalData = taskDTO.AdditionalData;
            task.IdUser = taskDTO.IdUser;
            task.IdTaskStatus = taskDTO.IdTaskStatus;

            var taskUpdated = await _repository.UpdateAsync(task);
            if (taskUpdated == null)
                return null;

            return new TasksDTO
            {
                IdTask = taskUpdated.IdTask,
                Title = taskUpdated.Title,
                Description = taskUpdated.Description,
                AdditionalData = taskUpdated.AdditionalData,
                IdUser = taskUpdated.IdUser,
                IdTaskStatus = taskUpdated.IdTaskStatus,
                CreateDate = taskUpdated.CreateDate
            };
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await _repository.DeleteAsync(id);
        }

        private void ValidateJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return;

            try
            {
                JsonDocument.Parse(json);
            }
            catch
            {
                throw new Exception("AdditionalData debe ser un JSON válido.");
            }
        }

    }
}
