using RepositoryContracts;

namespace CLI.UI.ManageUsers;

public class SingleUserView
{
    private readonly IUserRepository userRepository;

    public SingleUserView(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    public async Task ShowAsync()
    {
        Console.Write("Enter User ID: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int userId))
        {
            Console.WriteLine("Invalid ID");
            return;
        }

        try
        {
            var user = await userRepository.GetSingleAsync(userId);
            Console.WriteLine($"ID: {user.UserId}, Username: {user.Username}, Password: {user.Password}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"{ex.Message}");
        }
    }
}
