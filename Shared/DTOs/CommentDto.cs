using System;

namespace DTOs;

public class CommentDto
{
    public int CommentId { get; set; }
    public string Body { get; set; } = string.Empty;
    public int UserId { get; set; }
    public int PostId { get; set; }

}
