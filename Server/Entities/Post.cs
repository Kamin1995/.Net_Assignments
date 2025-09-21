namespace Entities;

public class Post
{
    public int PostId { get; set; }         // Unique ID
    public string Title { get; set; } = null!;
    public string Body { get; set; } = null!;
    public int UserId { get; set; }     // Foreign key: which User created the Post
}