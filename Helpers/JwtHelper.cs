using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RoleBasedJwt3TierMVC.Helpers
{
    public class JwtHelper
    {
        public static string GenerateToken(string email, string role)
        {
            // Use a 32-character secret key (256-bit)
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("ThisIsASuperSecretKey1234567890!"));

            var creds = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
