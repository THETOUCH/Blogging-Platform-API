using Microsoft.EntityFrameworkCore;

namespace Blogging_Platform_API
{
    public class ApplicationContext : DbContext
    {
        public DbSet<BlogPost> BlogPosts { get; set; }
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) =>
            Database.EnsureCreated();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BlogPost>().HasData(
                new BlogPost
                {
                    id = 1,
                    title = "First Post",
                    content = "This is the content of the first post.",
                    category = "General",
                    tags = new List<string?> { "Introduction", "Welcome" },
                    createdAt = DateTime.UtcNow,
                    updatedAt = DateTime.UtcNow
                },
                new BlogPost
                {
                    id = 2,
                    title = "Second Post",
                    content = "This is the content of the second post.",
                    category = "Tech",
                    tags = new List<string?> { "C#", ".NET" },
                    createdAt = DateTime.UtcNow,
                    updatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
