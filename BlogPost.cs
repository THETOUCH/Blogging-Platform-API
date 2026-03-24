namespace Blogging_Platform_API
{
    public class BlogPost
    {
        public int id { get; set; }
        public string? title { get; set; }
        public string? content { get; set; }
        public string? category { get; set; }
        public List<string?> tags { get; set; } = new List<string?>();
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }

        public BlogPost() { }

        public BlogPost(string title, string content, string category, List<string> tags)
        {
            this.title = title;
            this.content = content;
            this.category = category;
            this.tags = tags;
            this.createdAt = DateTime.UtcNow;
            this.updatedAt = DateTime.UtcNow;
        }
    }
}
