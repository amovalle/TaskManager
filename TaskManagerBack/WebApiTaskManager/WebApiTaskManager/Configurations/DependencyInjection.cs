using Microsoft.AspNetCore.DataProtection.Repositories;
using WebApiTaskManager.Repositories;
using WebApiTaskManager.Repositories.Interfaces;
using WebApiTaskManager.Services;
using WebApiTaskManager.Services.Interfaces;

namespace WebApiTaskManager.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddProjectDependencies(this IServiceCollection services)
        {
            // Usuarios
            services.AddScoped<IUsersService, UsersService>();
            services.AddScoped<IUsersRepository, UsersRepository>();
            // Estados de tarea
            services.AddScoped<ITaskStatusService, TaskStatusService>();
            services.AddScoped<ITaskStatusRepository, TaskStatusRepository>();
            // Tareas
            services.AddScoped<ITasksService, TasksService>();
            services.AddScoped<ITasksRepository, TasksRepository>();

            return services;
        }
    }
}
