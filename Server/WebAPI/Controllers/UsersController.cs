using DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RepositoryContracts;
using Entities;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class UsersController : ControllerBase
    {
        private readonly IUserRepository userRepo;

        public UsersController(IUserRepository userRep)
        {
            this.userRepo = userRep;
        }


        [HttpPost]
        public async Task<ActionResult<UserDto>> AddUser([FromBody] CreateUserDto request)
        {
            try
            {
                await VerifyUserNameIsAvailableAsync(request.Username);

                User user = new()
                {
                    Username = request.Username,
                    Password = request.Password
                };

                User created = await userRepo.AddAsync(user);

                UserDto dto = new()
                {
                    UserId = created.UserId,
                    Username = created.Username
                };

                return Created($"/users/{dto.UserId}", created);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }

        [HttpGet("{userId:int}")]
        public async Task<ActionResult<UserDto>> GetUserById([FromRoute] int userId)
        {
            try
            {
                User? user = await userRepo.GetSingleAsync(userId);

                if (user == null)
                    return NotFound($"User with ID {userId} not found.");

                UserDto dto = new()
                {
                    UserId = user.UserId,
                    Username = user.Username
                };

                return Ok(dto);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetManyUsers([FromQuery] string? usernameContains = null)
        {
            try
            {
                IQueryable<User> users = userRepo.GetMany();

                if (!string.IsNullOrEmpty(usernameContains))
                {
                    users = users
                    .Where(u => u.Username != null && u.Username.Contains(usernameContains, StringComparison.OrdinalIgnoreCase));
                }

                List<UserDto> dtos = users
                    .Select(u => new UserDto
                    {
                        UserId = u.UserId,
                        Username = u.Username ?? string.Empty
                    })
                    .ToList();

                return Ok(dtos);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        [HttpDelete("{userId:int}")]
        public async Task<ActionResult> DeleteUser([FromRoute] int userId)
        {
            try
            {
                await userRepo.DeleteAsync(userId);

                return Ok($"User with ID {userId} deleted successfully.");
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        [HttpPut("{userId:int}")]
        public async Task<ActionResult<UserDto>> UpdateUser([FromRoute] int userId, [FromBody] CreateUserDto request)
        {
            try
            {
                User? existingUser = await userRepo.GetSingleAsync(userId);
                if (existingUser == null)
                {
                    return NotFound($"User with ID {userId} not found.");
                }

                existingUser.Username = request.Username;
                existingUser.Password = request.Password;

                await userRepo.UpdateAsync(existingUser);

                UserDto dto = new()
                {
                    UserId = existingUser.UserId,
                    Username = existingUser.Username ?? string.Empty
                };

                return Ok(dto);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return StatusCode(500, e.Message);
            }
        }


        private async Task VerifyUserNameIsAvailableAsync(string username)
        {
            var existingUsers = userRepo.GetMany()
                .Where(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (existingUsers.Any())
                throw new InvalidOperationException($"Username '{username}' is already taken.");

            await Task.CompletedTask;
        }
    }
}
