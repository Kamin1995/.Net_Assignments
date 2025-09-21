using RepositoryContracts;
using Entities;

namespace CLI.UI.ManagePosts;

public class SinglePostView
{
    private readonly IPostRepository postRepository;
    private readonly ICommentRepository commentRepository;

    public SinglePostView(IPostRepository postRepository, ICommentRepository commentRepository)
    {
        this.postRepository = postRepository;
        this.commentRepository = commentRepository;
    }

    public async Task ShowAsync()
    {
        Console.Write("Enter Post ID to view details: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int postId))
        {
            Console.WriteLine("Invalid Post ID.");
            return;
        }

        try
        {
            var post = await postRepository.GetSingleAsync(postId);
            Console.WriteLine($"\n=== Post Details ===");
            Console.WriteLine($"ID: {post.PostId}");
            Console.WriteLine($"Title: {post.Title}");
            Console.WriteLine($"Body: {post.Body}");

            var comments = commentRepository.GetMany().Where(c => c.PostId == postId);

            if (!comments.Any())
            {
                Console.WriteLine("\n(No comments yet on this post)");
            }
            else
            {
                Console.WriteLine("\n--- Comments ---");
                foreach (var comment in comments)
                {
                    Console.WriteLine($"[{comment.CommentId}] User {comment.UserId}: {comment.Body}");
                }
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"{ex.Message}");
        }
    }
}
