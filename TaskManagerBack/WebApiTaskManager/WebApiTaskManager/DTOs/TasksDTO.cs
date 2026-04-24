namespace WebApiTaskManager.DTOs
{
    public class TasksDTO
    {
        public long IdTask { get; set; }

        public string Title { get; set; } = string.Empty!;

        public string Description { get; set; } = string.Empty!;

        public string? AdditionalData { get; set; }

        public long IdUser { get; set; }

        public string? Username { get; set; } = string.Empty!;

        public byte IdTaskStatus { get; set; }

        public string? StatusCode { get; set; } = string.Empty!;

        public string? StatusDescription { get; set; } = string.Empty!;

        public DateTime CreateDate { get; set; }
    }
}
