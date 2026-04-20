using Microsoft.AspNetCore.Identity;

namespace TaskTrackerApi.Models
{
    public class ApplicationUser : IdentityUser
    {
        // এখানে আপনি চাইলে ফুল নেম বা প্রোফাইল পিকচার যোগ করতে পারেন
        public string? FullName { get; set; }
    }
}