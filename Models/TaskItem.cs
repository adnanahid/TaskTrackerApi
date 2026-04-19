namespace TaskTrackerApi.Models
{
    public class TaskItem
    {
        // প্রতিটি টাস্কের একটি ইউনিক আইডি থাকবে যা ডেটাবেস নিজে থেকেই বাড়াবে (১, ২, ৩...)
        public int Id { get; set; }

        // টাস্কের নাম। 'string' মানে এটি টেক্সট হবে। 
        public string Title { get; set; } = string.Empty;

        // টাস্কের ডিটেইলস।
        public string Description { get; set; } = string.Empty;

        // কাজটি কি শেষ? ডিফল্টভাবে আমরা 'false' রাখছি।
        public bool IsCompleted { get; set; } = false;

        // প্রায়োরিটি (High/Medium/Low)
        public string Priority { get; set; } = "Low";
    }
}