namespace Entities;

public class Comment
{
    public int CommentId { get; set; }          // Unique ID
    public string Body { get; set; } = null!;
    public int UserId { get; set; }      // Foreign key: which User wrote the Comment
    public int PostId { get; set; }      // Foreign key: which Post this Comment belongs to
}
