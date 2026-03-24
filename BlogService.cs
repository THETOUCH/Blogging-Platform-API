using Microsoft.EntityFrameworkCore;

namespace Blogging_Platform_API
{
    public class BlogService : IBlogService
    {
        ApplicationContext db;
        public BlogService(ApplicationContext context) {
            db = context;
        }

        public async Task<IEnumerable<BlogPost>> GetAllBlogPosts() => await db.BlogPosts.ToListAsync();

        public async Task<BlogPost?> GetBlogPost(int id) => await db.BlogPosts.FirstOrDefaultAsync(post => post.id == id);

        public async Task<BlogPost> CreateBlogPost(DtoBlogPost newPost)
        {
            BlogPost blogPost = new BlogPost(
                newPost.title,
                newPost.content,
                newPost.category,
                newPost.tags
                );
            await db.BlogPosts.AddAsync(blogPost);
            await db.SaveChangesAsync();
            return blogPost;
        }

        public async Task<BlogPost> UpdateBlogPost(int id, DtoBlogPost updatedPost)
        {
            BlogPost? blogPost = await db.BlogPosts.FirstOrDefaultAsync(post => post.id == id);
            if (blogPost != null)
            {
                blogPost.title = updatedPost.title;
                blogPost.content = updatedPost.content;
                blogPost.category = updatedPost.category;
                blogPost.tags = updatedPost.tags;
                blogPost.updatedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();
                return blogPost;
            }
            return null!;
        }

        public async Task<bool> DeleteBlogPost(int id)
        {
            BlogPost? blogPost = await db.BlogPosts.FirstOrDefaultAsync(post => post.id == id);
            if (blogPost != null)
            {
                db.BlogPosts.Remove(blogPost);
                await db.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
