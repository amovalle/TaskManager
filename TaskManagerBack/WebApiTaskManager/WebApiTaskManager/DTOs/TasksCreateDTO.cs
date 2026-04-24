namespace WebApiTaskManager.DTOs
{
    public class TasksCreateDTO
    {
        public string Title { get; set; } = string.Empty!;

        public string Description { get; set; } = string.Empty!;

        public string? AdditionalData { get; set; }

        public long IdUser { get; set; }
    }
}
