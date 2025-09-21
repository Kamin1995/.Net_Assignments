using CLI.UI.ManageUsers;
using CLI.UI.ManagePosts;
using CLI.UI.ManageComments;
using RepositoryContracts;

namespace CLI.UI;

public class CliApp
{
    private readonly ManageUsersView manageUsers;
    private readonly ManagePostsView managePosts;
    private readonly ManageCommentsView manageComments;

    public CliApp(IUserRepository userRepository, ICommentRepository commentRepository, IPostRepository postRepository)
    {
        // User views
        var createUser = new CreateUserView(userRepository);
        var userList = new ListUsersView(userRepository);
        var singleUser = new SingleUserView(userRepository);
        this.manageUsers = new ManageUsersView(createUser, userList, singleUser);

        // Post views
        var createPost = new CreatePostView(postRepository);
        var postList = new ListPostsView(postRepository);
        var singlePost = new SinglePostView(postRepository, commentRepository);
        this.managePosts = new ManagePostsView(createPost, postList, singlePost);

        // Comment views
        var createComment = new CreateCommentView(commentRepository);
        var commentList = new ListCommentsView(commentRepository);
        var singleComment = new SingleCommentView(commentRepository);
        this.manageComments = new ManageCommentsView(createComment, commentList, singleComment);
    }

    public async Task StartAsync()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== MAIN MENU ===");
            Console.WriteLine("1. Manage Users");
            Console.WriteLine("2. Manage Posts");
            Console.WriteLine("3. Manage Comments");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await ManageUsersMenu();
                    break;
                case "2":
                    await ManagePostsMenu();
                    break;
                case "3":
                    await ManageCommentsMenu();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("❌ Invalid choice, try again.");
                    break;
            }
        }

        Console.WriteLine("Exiting CLI app...");
    }

    private async Task ManageUsersMenu()
    {
        Console.WriteLine("\n--- Manage Users ---");
        Console.WriteLine("1. Create User");
        Console.WriteLine("2. List Users");
        Console.WriteLine("3. Single User");
        Console.WriteLine("0. Back");
        Console.Write("Choose: ");

        string? choice = Console.ReadLine();
        switch (choice)
        {
            case "1": await manageUsers.CreateUserAsync(); break;
            case "2": manageUsers.UserList(); break;
            case "3": await manageUsers.SingleUserAsync(); break;
        }
    }

    private async Task ManagePostsMenu()
    {
        Console.WriteLine("\n--- Manage Posts ---");
        Console.WriteLine("1. Create Post");
        Console.WriteLine("2. List Posts");
        Console.WriteLine("3. Single Post (with comments)");
        Console.WriteLine("0. Back");
        Console.Write("Choose: ");

        string? choice = Console.ReadLine();
        switch (choice)
        {
            case "1": await managePosts.CreatePostAsync(); break;
            case "2": managePosts.ListPosts(); break;
            case "3": await managePosts.ShowSinglePostAsync(); break;
        }
    }

    private async Task ManageCommentsMenu()
    {
        Console.WriteLine("\n--- Manage Comments ---");
        Console.WriteLine("1. Create Comment");
        Console.WriteLine("2. List Comments");
        Console.WriteLine("3. Single Comment");
        Console.WriteLine("0. Back");
        Console.Write("Choose: ");

        string? choice = Console.ReadLine();
        switch (choice)
        {
            case "1": await manageComments.CreateCommentAsync(); break;
            case "2": manageComments.ListComments(); break;
            case "3": await manageComments.ShowSingleCommentAsync(); break;
        }
    }
}
