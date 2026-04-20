using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTrackerApi.Data;
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Controllers
{
    [Route("api/[controller]")] // এই API এর ঠিকানা হবে: http://localhost:5210/api/task
    [ApiController]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Constructor: এটি আপনার তৈরি করা AppDbContext (ডাটাবেস কানেকশন) কে এখানে নিয়ে আসে
        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        // ১. সব টাস্ক দেখার জন্য (GET: api/task)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
        {
            return await _context.Tasks.ToListAsync();
        }

        // ২. নতুন একটি টাস্ক যোগ করার জন্য (POST: api/task)
        [HttpPost]
        public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync(); // ডাটাবেসে সেভ করার কমান্ড
            return Ok(task);
        }

        // ৩. নির্দিষ্ট একটি টাস্ক আপডেট করার জন্য (PUT: api/task/{id})
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskItem task)
        {
            if (id != task.Id) return BadRequest("ID mismatch");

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

        // ৪. একটি টাস্ক ডিলিট করার জন্য (DELETE: api/task/{id})
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}