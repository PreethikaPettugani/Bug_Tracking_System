using BugTrackingSystem.DTOs;
using BugTrackingSystem.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace BugTrackingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BugController : ControllerBase
    {
        private readonly IBugService _bugService;

        public BugController(IBugService bugService)
        {
            _bugService = bugService;
        }

        [HttpPost("report")]
        public async Task<ActionResult<BugReadDto>> ReportBug(BugCreateDto dto)
        {
            var created = await _bugService.CreateBugAsync(dto);
            return CreatedAtAction(nameof(GetBug), new { id = created.Id }, created);
        }

        [HttpPut("assign/{bugId}")]
        public async Task<ActionResult<BugReadDto>> AssignBug(int bugId, BugAssignDto dto)
        {
            var assigned = await _bugService.AssignBugAsync(bugId, dto);
            if (assigned == null) return NotFound();
            return Ok(assigned);
        }

        [HttpPut("update-status/{bugId}")]
        public async Task<ActionResult<BugReadDto>> UpdateStatus(int bugId, [FromBody] BugStatusUpdateDto dto)
        {
            var updated = await _bugService.UpdateBugStatusAsync(bugId, dto);
            if (updated == null) return NotFound();
            return Ok("updated Sucessfully" );
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BugReadDto>>> GetAll()
        {
            var bugs = await _bugService.GetAllBugsAsync();
            return Ok(bugs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BugReadDto>> GetBug(int id)
        {
            var bug = await _bugService.GetBugByIdAsync(id);
            if (bug == null) return NotFound();
            return Ok(bug);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBug(int id)
        {
            var deleted = await _bugService.DeleteBugAsync(id);
            if (!deleted) return NotFound();

            return Ok("Deleted Successfully");
        }
    }
}
