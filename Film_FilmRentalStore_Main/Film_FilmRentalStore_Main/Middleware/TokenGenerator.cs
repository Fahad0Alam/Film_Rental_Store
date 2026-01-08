//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using Film_FilmRentalStore_Main.Models;
//using Microsoft.IdentityModel.Tokens;

//namespace Film_FilmRentalStore_Main.Middleware
//{
//    public class TokenGenerator
//    {
//        private readonly IConfiguration _configuration;

//        public TokenGenerator(IConfiguration configuration)

//        {
//            _configuration = configuration;
//        }

//        public string GenerateToken(User user)

//        {

//            var claims = new[]

//            {

//            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),

//            new Claim(ClaimTypes.Name, user.UserName),

//            new Claim(ClaimTypes.Role, user.RoleId?.ToString() ?? "0")

//            };

//            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

//            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            var token = new JwtSecurityToken(

//                issuer: _configuration["Jwt:Issuer"],

//                audience: _configuration["Jwt:Audience"],

//                claims: claims,

//                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])),

//                signingCredentials: creds

//            );

//            return new JwtSecurityTokenHandler().WriteToken(token);

//        }
//    }
//}


using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Film_FilmRentalStore_Main.Models;
using Microsoft.IdentityModel.Tokens;

namespace Film_FilmRentalStore_Main.Middleware
{
    public class TokenGenerator
    {
        private readonly IConfiguration _configuration;

        public TokenGenerator(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            // 1) Map RoleId -> RoleName (Option B: hard-coded)
            var roleName = MapRoleName(user.RoleId);

            // 2) Build claims with role NAME (not id)
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.Role, roleName) // IMPORTANT: role name for [Authorize(Roles="...")]
            };

            // 3) Signing key & creds
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]
                    ?? throw new InvalidOperationException("Jwt:Key missing")));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4) Token
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(_configuration["Jwt:ExpireMinutes"] ?? "60")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string MapRoleName(int? roleId) => roleId switch
        {
            1 => "admin",
            2 => "clerk",
            3 => "user",
            _ => "unknown"
        };
    }
}

