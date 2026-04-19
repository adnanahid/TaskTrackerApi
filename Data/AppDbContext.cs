using Microsoft.EntityFrameworkCore;
using TaskTrackerApi.Models; // আমাদের তৈরি করা Model-টি চেনার জন্য

namespace TaskTrackerApi.Data
{
    // এটি হচ্ছে আমাদের অ্যাপ এবং ডেটাবেসের মধ্যকার ব্রিজ
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // এই লাইনটি দিয়ে আমরা বলছি ডেটাবেসে 'Tasks' নামে একটি টেবিল তৈরি করো
        public DbSet<TaskItem> Tasks { get; set; }
    }
}