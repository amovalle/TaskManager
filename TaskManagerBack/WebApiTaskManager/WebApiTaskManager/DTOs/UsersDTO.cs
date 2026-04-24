namespace WebApiTaskManager.DTOs
{
    public class UsersDTO
    {
        public long IdUser { get; set; }

        public string Username { get; set; } = string.Empty!;

        public string FirstName { get; set; } = string.Empty!;

        public string LastName { get; set; } = string.Empty!;

        public string Email { get; set; } = string.Empty!;

        public DateTime CreateDate { get; set; }
    }
}
