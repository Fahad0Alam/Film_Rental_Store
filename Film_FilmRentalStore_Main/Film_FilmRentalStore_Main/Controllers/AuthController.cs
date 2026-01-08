using System.ComponentModel.DataAnnotations;
using Film_FilmRentalStore_Main.DTOs;
using Film_FilmRentalStore_Main.Middleware;
using Film_FilmRentalStore_Main.Models;
using Film_FilmRentalStore_Main.Repositories.UserR;
using Film_FilmRentalStore_Main.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Film_FilmRentalStore_Main.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IUserRepository _userRepository;
        private readonly TokenGenerator _jwtTokenService;
        private readonly IConfiguration _configuration;
        private readonly FilmRentalStoreDatabaseContext _databaseContext;
        UserDTOValidator validator = new UserDTOValidator();
        public AuthController(IUserRepository userRepository, TokenGenerator jwtTokenService, IConfiguration configuration, FilmRentalStoreDatabaseContext databaseContext)
        {
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
            _configuration = configuration;
            _databaseContext = databaseContext;
        }


        [AllowAnonymous]

        [HttpPost("Post")]

        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto)

        {

            if (registerDto == null || string.IsNullOrEmpty(registerDto.UserName) || string.IsNullOrEmpty(registerDto.Password))

                return BadRequest("Invalid registration data.");

            var existingUser = await _userRepository.GetUserByUserNameAsync(registerDto.UserName);

            if (existingUser != null)

                return BadRequest("Username already exists.");

            var userDto = new UserDTO

            {

                UserName = registerDto.UserName,

                RoleId = (int)registerDto.RoleId,

                Password = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),


            };

            var result = validator.Validate(userDto);

            if (!result.IsValid)

            {

                var errors = result.Errors.Select(e => e.ErrorMessage).ToList();

                return BadRequest(errors);

            }

            if (await _userRepository.RegisterUserAsync(userDto) == null)
                return BadRequest("Admin Already exists");

            //await _userRepository.RegisterUserAsync(userDto); 

            return Ok(new

            {

                code = "POSTSUCCESS",

                message = "User added successfully"

            });

        }

        [HttpPost("Login")]

        public async Task<IActionResult> Login([FromBody] LoginDTO login)

        {

            if (login == null || string.IsNullOrEmpty(login.UserName) || string.IsNullOrEmpty(login.Password))

                return BadRequest("Invalid login credentials.");

            var validatedUser = await _userRepository.ValidateUserAsync(login.UserName, login.Password);

            if (validatedUser == null)

                return Unauthorized("Invalid username or password.");

            var token = _jwtTokenService.GenerateToken(validatedUser);

            return Ok(new

            {

                Token = token,

                UserId = validatedUser.UserId,

                Role = _databaseContext.Roles.FirstOrDefault(r => r.RoleId == validatedUser.RoleId).RoleName

            });

        }


    }
}



