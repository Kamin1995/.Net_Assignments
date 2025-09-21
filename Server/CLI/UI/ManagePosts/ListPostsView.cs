using RepositoryContracts;
using Entities;

namespace CLI.UI.ManagePosts;

public class ListPostsView
{
    private readonly IPostRepository postRepository;

    public ListPostsView(IPostRepository postRepository)
    {
        this.postRepository = postRepository;
    }

    public void ShowList()
    {
        IQueryable<Post> posts = postRepository.GetMany();

        if (!posts.Any())
        {
            Console.WriteLine("No posts found.");
            return;
        }

        Console.WriteLine("=== All Posts ===");
        foreach (var post in posts)
        {
            Console.WriteLine($"PostId: {post.PostId}, Title: {post.Title}, UserId: {post.UserId}");
        }
    }
}
