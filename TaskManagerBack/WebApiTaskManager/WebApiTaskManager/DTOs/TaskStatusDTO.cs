namespace WebApiTaskManager.DTOs
{
    public class TaskStatusDTO
    {
        public byte IdTaskStatus { get; set; }

        public string Code { get; set; } = string.Empty!;

        public string Description { get; set; } = string.Empty!;

        public DateTime CreateDate { get; set; }
    }
}
