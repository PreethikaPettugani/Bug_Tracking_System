using BugTrackingSystem.Enum;

namespace BugTrackingSystem.DTOs
{
    public class BugCreateDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int ReporterId { get; set; }
        public Priority Priority { get; set; }
    }
}
