using Microsoft.EntityFrameworkCore;

namespace Blogging_Platform_API
{
    public class BlogService : IBlogService
    {
        ApplicationContext db;
        public BlogService(ApplicationContext context) {
            db = context;
        }

        public async Task<IEnumerable<BlogPost>> GetAllBlogPosts(string? term)
        {
            if (term != null)
            {
                return await db.BlogPosts.Where(post =>
                    post.title != null && post.title.Contains(term) ||
                    post.content != null && post.content.Contains(term) ||
                    post.category != null && post.category.Contains(term) ||
                    post.tags != null && post.tags.Any(tag => tag != null && tag.Contains(term))
                ).ToListAsync();
            }
            return await db.BlogPosts.ToListAsync();
        }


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
