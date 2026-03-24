using Microsoft.AspNetCore.Mvc;

namespace Blogging_Platform_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BlogController : ControllerBase
    {
        private IBlogService blogService;
        public BlogController(IBlogService blogService) {
        this.blogService = blogService;
        }

        [HttpGet]
        [Route("posts")]
        public async Task<ActionResult<List<BlogPost>>> GetAllBlogPosts()
        {
            IEnumerable<BlogPost> enumerable = await blogService.GetAllBlogPosts();
            if (enumerable != null)
            {
                return Ok(enumerable.ToList());
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("posts/{id}")]
        public async Task<ActionResult<BlogPost>> GetBlogPost(int id)
        {
            BlogPost? blogPost = await blogService.GetBlogPost(id);
            if (blogPost != null)
            {
                return Ok(blogPost);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("posts/{id}")]
        public async Task<ActionResult> DeleteBlogPost(int id)
        {
            bool check = await blogService.DeleteBlogPost(id);
            if (check)
            {
                return NoContent();
            }
            return NotFound();

        }

        [HttpPut]
        [Route("posts/{id}")]
        public async Task<ActionResult> UpdateBlogPost(int id, [FromBody] DtoBlogPost updatedPost)
        {
            BlogPost blogPost = await blogService.UpdateBlogPost(id, updatedPost);
            if (blogService != null)
            {
                return Ok(blogPost);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("posts")]
        public async Task<ActionResult> CreateBlogPost([FromBody] DtoBlogPost newPost)
        {
            BlogPost blogPost = await blogService.CreateBlogPost(newPost);
            if (blogPost != null)
            {
                return CreatedAtAction(nameof(GetBlogPost), new { id = blogPost.id }, blogPost);
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
