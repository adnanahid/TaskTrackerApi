using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using TaskTrackerApi.Data;
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);
            
            return await _context.Tasks
                .Where(t => t.UserId == userEmail)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);
            
            task.UserId = userEmail!; 

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return Ok(task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskItem task)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);

            if (id != task.Id) return BadRequest("ID mismatch");
            
            var existingTask = await _context.Tasks.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userEmail);

            if (existingTask == null) return NotFound("Task not found or unauthorized");

            task.UserId = userEmail!; 
            _context.Entry(task).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Tasks.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);

            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userEmail);

            if (task == null) return NotFound("Task not found or unauthorized");

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}