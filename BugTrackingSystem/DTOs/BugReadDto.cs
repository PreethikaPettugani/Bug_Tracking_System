using BugTrackingSystem.Enum;

namespace BugTrackingSystem.DTOs
{
    public class BugReadDto
    {
        public int Id { get; set; }
        public string? Title { get; set; } 
        public string? Description { get; set; }
        public string? ReporterUsername { get; set; } 
        public string? AssigneeUsername { get; set; }
        public Priority Priority { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
