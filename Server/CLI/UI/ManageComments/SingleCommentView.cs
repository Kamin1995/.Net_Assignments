using RepositoryContracts;

namespace CLI.UI.ManageComments;

public class SingleCommentView
{
    private readonly ICommentRepository commentRepository;

    public SingleCommentView(ICommentRepository commentRepository)
    {
        this.commentRepository = commentRepository;
    }

    public async Task ShowAsync()
    {
        Console.Write("Enter Comment ID: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int commentId))
        {
            Console.WriteLine("Invalid Comment ID.");
            return;
        }

        try
        {
            var comment = await commentRepository.GetSingleAsync(commentId);
            Console.WriteLine("\n=== Comment Details ===");
            Console.WriteLine($"CommentId: {comment.CommentId}");
            Console.WriteLine($"PostId: {comment.PostId}");
            Console.WriteLine($"UserId: {comment.UserId}");
            Console.WriteLine($"Body: {comment.Body}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"{ex.Message}");
        }
    }
}