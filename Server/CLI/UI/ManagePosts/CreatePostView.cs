using Entities;
using RepositoryContracts;

namespace CLI.UI.ManagePosts;

public class CreatePostView
{
    private readonly IPostRepository postRepository;

    public CreatePostView(IPostRepository postRepository)
    {
        this.postRepository = postRepository;
    }

    public async Task ShowAsync()
    {
        Console.WriteLine("=== Create Post ===");

        Console.Write("Title: ");
        string? title = Console.ReadLine();

        Console.Write("Body: ");
        string? body = Console.ReadLine();

        Console.Write("User ID (author): ");
        string? userInput = Console.ReadLine();

        if (!int.TryParse(userInput, out int userId))
        {
            Console.WriteLine("Invalid User ID.");
            return;
        }

        var post = new Post
        {
            Title = title ?? string.Empty,
            Body = body ?? string.Empty,
            UserId = userId
        };

        await postRepository.AddAsync(post);

        Console.WriteLine($"Post '{title}' created with ID: {post.PostId}");
    }
}
