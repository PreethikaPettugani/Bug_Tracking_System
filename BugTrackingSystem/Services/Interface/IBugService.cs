using BugTrackingSystem.DTOs;

namespace BugTrackingSystem.Services.Interface
{
    public interface IBugService
    {
        Task<BugReadDto> CreateBugAsync(BugCreateDto bugDto);
        Task<BugReadDto?> GetBugByIdAsync(int id);
        Task<IEnumerable<BugReadDto>> GetAllBugsAsync();
        Task<BugReadDto?> AssignBugAsync(int bugId, BugAssignDto assignDto);
        Task<BugReadDto?> UpdateBugStatusAsync(int bugId, BugStatusUpdateDto statusDto);
        Task<bool> DeleteBugAsync(int bugId);
    }
}
