using BugTrackingSystem.Data;
using BugTrackingSystem.DTOs;
using BugTrackingSystem.Models;
using BugTrackingSystem.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace BugTrackingSystem.Services
{
    public class ProjectService : IProjectService
    {
        private readonly BugDbContext _context;

        public ProjectService(BugDbContext context)
        {
            _context = context;
        }

        public async Task<ProjectReadDto> CreateProjectAsync(ProjectCreateDto dto)
        {
            var project = new Project
            {
                ProjectName = dto.ProjectName,
                BugId = dto.BugId
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return MapToDto(project);
        }

        public async Task<IEnumerable<ProjectReadDto>> GetAllProjectsAsync()
        {
            var projects = await _context.Projects.ToListAsync();
            return projects.Select(MapToDto);
        }

        public async Task<ProjectReadDto?> GetProjectByIdAsync(int id)
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.ProjectId == id);
            return project == null ? null : MapToDto(project);
        }

        public async Task<ProjectReadDto?> UpdateProjectAsync(int id, ProjectUpdateDto dto)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return null;

            project.ProjectName = dto.ProjectName;
            project.BugId = dto.BugId;

            await _context.SaveChangesAsync();

            return MapToDto(project);
        }
        public async Task<bool> DeleteProjectAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null) return false;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return true;
        }

        private static ProjectReadDto MapToDto(Project project)
        {
            return new ProjectReadDto
            {
                ProjectId = project.ProjectId,
                ProjectName = project.ProjectName,
                BugId = project.BugId
            };
        }
    }
}
