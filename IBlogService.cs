namespace Blogging_Platform_API
{
    public interface IBlogService
    {
        Task<IEnumerable<BlogPost>> GetAllBlogPosts(string? term);
        Task<BlogPost?> GetBlogPost(int id);
        Task<BlogPost> CreateBlogPost(DtoBlogPost newPost);
        Task<BlogPost> UpdateBlogPost(int id, DtoBlogPost updatedPost);
        Task<bool> DeleteBlogPost(int id);
    }
}
