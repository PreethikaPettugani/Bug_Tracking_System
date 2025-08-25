using BugTrackingSystem.Data;
using BugTrackingSystem.DTOs;
using BugTrackingSystem.Enum;
using BugTrackingSystem.Models;
using BugTrackingSystem.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace BugTrackingSystem.Services
{
    public class BugService : IBugService
    {
        private readonly BugDbContext _context;

        public BugService(BugDbContext context)
        {
            _context = context;
        }

        public async Task<BugReadDto> CreateBugAsync(BugCreateDto bugDto)
        {
            var reporter = await _context.Users.FindAsync(bugDto.ReporterId);
            if (reporter == null || reporter.Role != "Tester")
                throw new Exception("Invalid Reporter");

            var bug = new Bug
            {
                Title = bugDto.Title,
                Description = bugDto.Description,
                ReporterId = bugDto.ReporterId,
                Priority = bugDto.Priority,
                Status = Status.Open,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bugs.Add(bug);
            await _context.SaveChangesAsync();

            return await GetBugByIdAsync(bug.Id) ?? throw new Exception("Creation failed");
        }

        public async Task<BugReadDto?> GetBugByIdAsync(int id)
        {
            var bug = await _context.Bugs
                .Include(b => b.Reporter)
                .Include(b => b.Assignee)
                .FirstOrDefaultAsync(b => b.Id == id);

            return bug == null ? null : MapToDto(bug);
        }

        public async Task<IEnumerable<BugReadDto>> GetAllBugsAsync()
        {
            var bugs = await _context.Bugs
                .Include(b => b.Reporter)
                .Include(b => b.Assignee)
                .ToListAsync();

            return bugs.Select(MapToDto);
        }

        public async Task<BugReadDto?> AssignBugAsync(int bugId, BugAssignDto assignDto)
        {
            var admin = await _context.Users.FindAsync(assignDto.AdminId);
            if (admin == null || admin.Role != "Admin")
                throw new Exception("Only Admin can assign");

            var developer = await _context.Users.FindAsync(assignDto.DeveloperId);
            if (developer == null || developer.Role != "Developer")
                throw new Exception("Invalid Developer");

            var bug = await _context.Bugs.FindAsync(bugId);
            if (bug == null)
                return null;

            bug.AssignedToUserId = developer.Id;
            bug.Status = Status.InProgress;
            await _context.SaveChangesAsync();

            var updatedBug = await _context.Bugs
        .Include(b => b.Reporter)
        .Include(b => b.Assignee)
        .FirstOrDefaultAsync(b => b.Id == bugId);

            return updatedBug == null ? null : MapToDto(updatedBug);
        }

        public async Task<BugReadDto?> UpdateBugStatusAsync(int bugId, BugStatusUpdateDto statusDto)
        {
            var developer = await _context.Users.FindAsync(statusDto.DeveloperId);
            if (developer == null || developer.Role != "Developer")
                throw new Exception("Only Developers can update status");

            var bug = await _context.Bugs.FindAsync(bugId);
            if (bug == null)
                return null;

            if (bug.AssignedToUserId != statusDto.DeveloperId)
                throw new Exception("Bug not assigned to this developer");

            bug.Status = statusDto.Status;
            await _context.SaveChangesAsync();

            return await GetBugByIdAsync(bugId);
        }

        private static BugReadDto MapToDto(Bug bug)
        {
            return new BugReadDto
            {
                Id = bug.Id,
                Title = bug.Title,
                Description = bug.Description,
                Status = bug.Status,
                CreatedAt = bug.CreatedAt,
                ReporterUsername = bug.Reporter?.Username ?? "",
                AssigneeUsername = bug.Assignee?.Username
            };
        }
        public async Task<bool> DeleteBugAsync(int bugId)
        {
            var bug = await _context.Bugs.FindAsync(bugId);
            if (bug == null) return false;

            _context.Bugs.Remove(bug);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
