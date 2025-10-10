using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DTOs;
using Entities;
using RepositoryContracts;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentRepository commentRepo;
        private readonly IUserRepository userRepo;

        public CommentsController(ICommentRepository commentRepo)
        {
            this.commentRepo = commentRepo;
        }

        [HttpPost]
        public async Task<ActionResult<CommentDto>> AddComment([FromBody] CreateCommentDto request)
        {
            try
            {
                Comment comment = new()
                {
                    Body = request.Body,
                    UserId = request.UserId,
                    PostId = request.PostId
                };

                Comment created = await commentRepo.AddAsync(comment);

                // Optional: get username (only if userRepo is available)
                string authorName = "Unknown";
                try
                {
                    var user = await userRepo.GetSingleAsync(created.UserId);
                    if (user != null)
                        authorName = user.Username;
                }
                catch { /* Ignore if userRepo not injected */ }

                CommentDto dto = new()
                {
                    CommentId = created.CommentId,
                    Body = created.Body ?? string.Empty,
                    UserId = created.UserId,
                    PostId = created.PostId
                    // Optional: add AuthorName = authorName
                };

                return Created($"/comments/{dto.CommentId}", dto);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        [HttpGet("{commentId:int}")]
        public async Task<ActionResult<CommentDto>> GetCommentById([FromRoute] int commentId)
        {
            try
            {
                Comment? comment = await commentRepo.GetSingleAsync(commentId);
                if (comment == null)
                    return NotFound($"Comment with ID {commentId} not found.");

                var user = await userRepo.GetSingleAsync(comment.UserId);

                CommentDto dto = new()
                {
                    CommentId = comment.CommentId,
                    Body = comment.Body ?? string.Empty,
                    UserId = comment.UserId,
                    PostId = comment.PostId
                    // Optional: AuthorName = user?.Username ?? "Unknown"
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


        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetManyComments(
        [FromQuery] int? postId = null,
        [FromQuery] int? userId = null)
        {
            try
            {
                IQueryable<Comment> comments = commentRepo.GetMany();

                if (postId.HasValue)
                    comments = comments.Where(c => c.PostId == postId.Value);

                if (userId.HasValue)
                    comments = comments.Where(c => c.UserId == userId.Value);

                List<CommentDto> dtos = new();

                foreach (var comment in comments)
                {
                    string authorName = "Unknown";
                    try
                    {
                        var user = await userRepo.GetSingleAsync(comment.UserId);
                        if (user != null)
                            authorName = user.Username;
                    }
                    catch
                    {
                        // Ignore username lookup failure
                    }

                    dtos.Add(new CommentDto
                    {
                        CommentId = comment.CommentId,
                        Body = comment.Body ?? string.Empty,
                        UserId = comment.UserId,
                        PostId = comment.PostId
                        // Optional: AuthorName = authorName
                    });
                }

                return Ok(dtos);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        [HttpDelete("{commentId:int}")]
        public async Task<ActionResult<CommentDto>> DeleteComment([FromRoute] int commentId)
        {
            try
            {
                Comment? existingComment = await commentRepo.GetSingleAsync(commentId);
                if (existingComment == null)
                    return NotFound($"Comment with ID {commentId} not found.");

                await commentRepo.DeleteAsync(commentId);

                string authorName = "Unknown";
                try
                {
                    var user = await userRepo.GetSingleAsync(existingComment.UserId);
                    if (user != null)
                        authorName = user.Username;
                }
                catch
                {
                    // ignore lookup errors
                }

                CommentDto dto = new()
                {
                    CommentId = existingComment.CommentId,
                    Body = existingComment.Body ?? string.Empty,
                    UserId = existingComment.UserId,
                    PostId = existingComment.PostId
                    // Optional: AuthorName = authorName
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


        [HttpPut("{commentId:int}")]
        public async Task<ActionResult<CommentDto>> UpdateComment([FromRoute] int commentId, [FromBody] CreateCommentDto request)
        {
            try
            {
                Comment? existingComment = await commentRepo.GetSingleAsync(commentId);
                if (existingComment == null)
                    return NotFound($"Comment with ID {commentId} not found.");

                existingComment.Body = request.Body;
                existingComment.UserId = request.UserId;
                existingComment.PostId = request.PostId;

                await commentRepo.UpdateAsync(existingComment);

                string authorName = "Unknown";
                try
                {
                    var user = await userRepo.GetSingleAsync(existingComment.UserId);
                    if (user != null)
                        authorName = user.Username;
                }
                catch
                {
                    // ignore username lookup errors
                }

                CommentDto dto = new()
                {
                    CommentId = existingComment.CommentId,
                    Body = existingComment.Body ?? string.Empty,
                    UserId = existingComment.UserId,
                    PostId = existingComment.PostId
                    // Optional: AuthorName = authorName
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
