using AutoMapper;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Models;
using Microsoft.EntityFrameworkCore;

namespace Film_FilmRentalStore_Main.Repositories.UserR
{
    public class UserRepository : IUserRepository
    {
        private readonly FilmRentalStoreDatabaseContext _context;
        private readonly IMapper _mapper;
        public UserRepository(FilmRentalStoreDatabaseContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<string> LoginAsync(UserDTO userDTO)
        {
            var userEntity = _context.Users
                .FirstOrDefault(u => u.UserName.ToLower() == userDTO.UserName.ToLower() && u.Password == userDTO.Password);
            if (userEntity == null)
            {
                return await Task.FromResult<string>(null); // Invalid credentials
            }
            return await Task.FromResult(userEntity.UserName); // Return the username on successful login
        }
        public async Task<UserDTO> GetUserByIdAsync(int userId)
        {
            var userEntity = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (userEntity == null)
            {
                return await Task.FromResult<UserDTO>(null); // or throw an exception, depending on your error handling strategy
            }
            return await Task.FromResult(_mapper.Map<UserDTO>(userEntity));
        }


        public async Task<User> GetUserByUserNameAsync(string userName)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
        }
        public async Task<User?> ValidateUserAsync(string username, string password)
        {
            var user = await _context.Users
        .FirstOrDefaultAsync(u => u.UserName.ToLower() == username.ToLower());

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                return user;
            }

            return null;
        }
        public async Task<UserDTO> RegisterUserAsync(UserDTO userDto)
        {
            if (userDto.RoleId == 1)
                return null;
            var userEntity = _mapper.Map<User>(userDto);
            _context.Users.Add(userEntity);
            await _context.SaveChangesAsync();
            return _mapper.Map<UserDTO>(userEntity);
        }
    }
}
