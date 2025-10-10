using System;

namespace DTOs;

public class PostDto
{
    public int PostId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public int UserId { get; set; }

}
