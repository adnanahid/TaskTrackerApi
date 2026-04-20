namespace TaskTrackerApi.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty; 
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public string Priority { get; set; } = "Low";
    }
}