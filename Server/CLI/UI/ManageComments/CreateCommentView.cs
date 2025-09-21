using Entities;
using RepositoryContracts;

namespace CLI.UI.ManageComments;

public class CreateCommentView
{
    private readonly ICommentRepository commentRepository;

    public CreateCommentView(ICommentRepository commentRepository)
    {
        this.commentRepository = commentRepository;
    }

    public async Task ShowAsync()
    {
        Console.WriteLine("=== Create Comment ===");

        Console.Write("Enter Post ID: ");
        string? postInput = Console.ReadLine();
        if (!int.TryParse(postInput, out int postId))
        {
            Console.WriteLine("Invalid Post ID.");
            return;
        }

        Console.Write("Enter User ID: ");
        string? userInput = Console.ReadLine();
        if (!int.TryParse(userInput, out int userId))
        {
            Console.WriteLine("Invalid User ID.");
            return;
        }

        Console.Write("Enter Comment: ");
        string? body = Console.ReadLine();

        var newComment = new Comment
        {
            PostId = postId,
            UserId = userId,
            Body = body ?? string.Empty
        };

        await commentRepository.AddAsync(newComment);

        Console.WriteLine($"Comment added on Post {postId} by User {userId}: {body}");
    }
}
