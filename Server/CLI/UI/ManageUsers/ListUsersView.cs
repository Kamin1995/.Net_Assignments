using RepositoryContracts;

namespace CLI.UI.ManageUsers;

public class ListUsersView
{
    private readonly IUserRepository userRepository;

    public ListUsersView(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    public void ShowList()
    {
        Console.WriteLine("=== All Users ===");

        var users = userRepository.GetMany();

        foreach (var user in users)
        {
            Console.WriteLine($"ID: {user.UserId}, Username: {user.Username}");
        }

        if (!users.Any())
        {
            Console.WriteLine("No users found.");
        }
    }
}