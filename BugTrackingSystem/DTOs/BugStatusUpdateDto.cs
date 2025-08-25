using BugTrackingSystem.Enum;

namespace BugTrackingSystem.DTOs
{
    public class BugStatusUpdateDto
    {
        public int DeveloperId { get; set; }
        public Status Status { get; set; }
    }
}
