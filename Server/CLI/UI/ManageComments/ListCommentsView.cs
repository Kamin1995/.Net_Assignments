using RepositoryContracts;
using Entities;

namespace CLI.UI.ManageComments;

public class ListCommentsView
{
    private readonly ICommentRepository commentRepository;

    public ListCommentsView(ICommentRepository commentRepository)
    {
        this.commentRepository = commentRepository;
    }

    public void ShowList()
    {
        IQueryable<Comment> comments = commentRepository.GetMany();

        if (!comments.Any())
        {
            Console.WriteLine("No comments found.");
            return;
        }

        Console.WriteLine("=== All Comments ===");
        foreach (var comment in comments)
        {
            Console.WriteLine($"CommentId: {comment.CommentId}, PostId: {comment.PostId}, UserId: {comment.UserId}, Body: {comment.Body}");
        }
    }
}
