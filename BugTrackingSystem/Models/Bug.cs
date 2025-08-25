using BugTrackingSystem.Enum;

namespace BugTrackingSystem.Models
{
    public class Bug
    {
        public int Id { get; set; }
        public string? Title {  get; set; }
        public string? Description { get; set; }
        public Priority Priority { get; set; }
        public Status Status { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int ReporterId { get; set; }
        public User? Reporter { get; set; }

        public int? AssignedToUserId { get; set; }
        public User? Assignee { get; set; }

   


    }
}
