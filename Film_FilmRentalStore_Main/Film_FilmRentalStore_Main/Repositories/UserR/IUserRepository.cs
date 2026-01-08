using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;

namespace Film_FilmRentalStore_Main.Repositories.UserR
{
    public interface IUserRepository
    {
        Task<string> LoginAsync(DTOs.UserDTO userDTO);
        Task<DTOs.UserDTO> GetUserByIdAsync(int userId);
        Task<Models.User?> ValidateUserAsync(string username, string password);
        Task<User> GetUserByUserNameAsync(string userName);
        Task<UserDTO> RegisterUserAsync(DTOs.UserDTO userDTO);

    }
}
