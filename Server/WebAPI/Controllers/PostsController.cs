using DTOs;
using Entities;
using RepositoryContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostRepository postRepo;

        public PostsController(IPostRepository postRepo)
        {
            this.postRepo = postRepo;
        }

        [HttpPost]
        public async Task<ActionResult<PostDto>> AddPost([FromBody] CreatePostDto request)
        {
            try
            {
                Post post = new()
                {
                    Title = request.Title,
                    Body = request.Body,
                    UserId = request.UserId
                };

                Post created = await postRepo.AddAsync(post);

                PostDto dto = new()
                {
                    PostId = created.PostId,
                    Title = created.Title ?? string.Empty,
                    Body = created.Body ?? string.Empty,
                    UserId = created.UserId
                };

                // dto.AuthorName = "Unknown"; 


                return Created($"/posts/{dto.PostId}", dto);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        [HttpGet("{postId:int}")]
        public async Task<ActionResult<PostDto>> GetPostById([FromRoute] int postId)
        {
            try
            {
                Post? post = await postRepo.GetSingleAsync(postId);

                if (post == null)
                    return NotFound($"Post with ID {postId} not found.");

                PostDto dto = new()
                {
                    PostId = post.PostId,
                    Title = post.Title ?? string.Empty,
                    Body = post.Body ?? string.Empty,
                    UserId = post.UserId
                };

                return Ok(dto);
            }
            catch (InvalidOperationException ex)
            {
                // FileRepository throws this if post not found
                return NotFound(ex.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetManyPosts(
        [FromQuery] string? titleContains = null,
        [FromQuery] int? userId = null)
        {
            try
            {
                IQueryable<Post> posts = postRepo.GetMany();

                if (!string.IsNullOrEmpty(titleContains))
                {
                    posts = posts.Where(p => p.Title != null &&
                        p.Title.Contains(titleContains, StringComparison.OrdinalIgnoreCase));
                }

                if (userId.HasValue)
                {
                    posts = posts.Where(p => p.UserId == userId.Value);
                }

                List<PostDto> dtos = posts.Select(p => new PostDto
                {
                    PostId = p.PostId,
                    Title = p.Title ?? string.Empty,
                    Body = p.Body ?? string.Empty,
                    UserId = p.UserId
                })
                    .ToList();

                return Ok(dtos);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        [HttpDelete("{postId:int}")]
        public async Task<ActionResult<PostDto>> DeletePost([FromRoute] int postId)
        {
            try
            {
                Post? existingPost = await postRepo.GetSingleAsync(postId);
                if (existingPost == null)
                    return NotFound($"Post with ID {postId} not found.");

                await postRepo.DeleteAsync(postId);

                PostDto dto = new()
                {
                    PostId = existingPost.PostId,
                    Title = existingPost.Title ?? string.Empty,
                    Body = existingPost.Body ?? string.Empty,
                    UserId = existingPost.UserId
                    // Can later add: AuthorName = "Unknown"
                };

                return Ok(dto);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        [HttpPut("{postId:int}")]
        public async Task<ActionResult<PostDto>> UpdatePost([FromRoute] int postId, [FromBody] CreatePostDto request)
        {
            try
            {
                Post? existingPost = await postRepo.GetSingleAsync(postId);
                if (existingPost == null)
                    return NotFound($"Post with ID {postId} not found.");

                existingPost.Title = request.Title;
                existingPost.Body = request.Body;
                existingPost.UserId = request.UserId;

                await postRepo.UpdateAsync(existingPost);

                PostDto dto = new()
                {
                    PostId = existingPost.PostId,
                    Title = existingPost.Title ?? string.Empty,
                    Body = existingPost.Body ?? string.Empty,
                    UserId = existingPost.UserId
                    // Optional: AuthorName = "Unknown"
                };

                return Ok(dto);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }
    }
}
