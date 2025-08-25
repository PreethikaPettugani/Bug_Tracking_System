namespace BugTrackingSystem.DTOs
{
    public class UserCreateDto
    {
        public string? Username { get; set; }
        public string Role { get; set; } = "Tester";
    }
}
