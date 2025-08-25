using BugTrackingSystem.DTOs;

namespace BugTrackingSystem.Services.Interface
{
    public interface IProjectService
    {
        Task<ProjectReadDto> CreateProjectAsync(ProjectCreateDto dto);
        Task<IEnumerable<ProjectReadDto>> GetAllProjectsAsync();
        Task<ProjectReadDto?> GetProjectByIdAsync(int Projectid);
        Task<ProjectReadDto?> UpdateProjectAsync(int id, ProjectUpdateDto dto);

        Task<bool> DeleteProjectAsync(int id);
    }
}
