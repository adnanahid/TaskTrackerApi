using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims; // ইউজার আইডি বের করার জন্য এটি আবশ্যিক
using TaskTrackerApi.Data;
using TaskTrackerApi.Models;

namespace TaskTrackerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // লগইন ছাড়া এই কন্ট্রোলারের কোনো মেথড কাজ করবে না
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskController(AppDbContext context)
        {
            _context = context;
        }

        // ১. শুধুমাত্র বর্তমান লগইন করা ইউজারের টাস্কগুলো দেখা
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks()
        {
            // টোকেন থেকে ইউজারের ইমেইল বের করা
            var userEmail = User.FindFirstValue(ClaimTypes.Name);
            
            // ডাটাবেস থেকে শুধু ওই ইউজারের টাস্কগুলো ফিল্টার করা
            return await _context.Tasks
                .Where(t => t.UserId == userEmail)
                .ToListAsync();
        }

        // ২. নতুন টাস্ক যোগ করার সময় ইউজারের আইডি অটোমেটিক সেট করা
        [HttpPost]
        public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);
            
            // টাস্ক অবজেক্টে ইউজারের ইমেইলটি বসিয়ে দেওয়া
            task.UserId = userEmail!; 

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return Ok(task);
        }

        // ৩. নিজের টাস্ক আপডেট করা (অন্যের টাস্ক আপডেট করতে পারবে না)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskItem task)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);

            // চেক করা হচ্ছে যে আইডি ঠিক আছে কি না এবং এই টাস্কটি এই ইউজারের কি না
            if (id != task.Id) return BadRequest("ID mismatch");
            
            // ডাটাবেস থেকে চেক করা হচ্ছে টাস্কটি আসলেই এই ইউজারের কি না
            var existingTask = await _context.Tasks.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userEmail);

            if (existingTask == null) return NotFound("Task not found or unauthorized");

            task.UserId = userEmail!; // নিশ্চিত করা হচ্ছে UserId যেন পরিবর্তন না হয়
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

        // ৪. নিজের টাস্ক ডিলিট করা
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);

            // শুধুমাত্র নিজের আইডি এবং ইউজারের ইমেইল মিললে তবেই টাস্কটি খুঁজে বের করো
            var task = await _context.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userEmail);

            if (task == null) return NotFound("Task not found or unauthorized");

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}