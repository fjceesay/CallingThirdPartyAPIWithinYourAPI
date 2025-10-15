using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using moviesapi_pj.Models;
using moviesapi_pj.Services;

namespace moviesapi_pj.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JsonPlaceholderController : ControllerBase
    {
        private readonly JsonPlaceholderService _jsonPlaceholderService;

        public JsonPlaceholderController(JsonPlaceholderService jsonPlaceholderService)
        {
            _jsonPlaceholderService = jsonPlaceholderService;
        }

        [HttpGet("posts")]
        public async Task<ActionResult<IEnumerable<Post>>> GetPosts()
        {
            var posts = await _jsonPlaceholderService.GetPostsAsync();
            return Ok(posts);
        }
        [HttpGet("posts/{id}")]
        public async Task<ActionResult<Post>> GetPost(int id)
        {
            var post = await _jsonPlaceholderService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }
            return Ok(post);
        }
        [HttpPost("posts")]
        public async Task<ActionResult<Post>> CreatePost(Post newPost)
        {
            var createdPost = await _jsonPlaceholderService.CreatePostAsync(newPost);
            return CreatedAtAction(nameof(GetPost), new { id = createdPost.Id }, createdPost);
        }
    }
}
