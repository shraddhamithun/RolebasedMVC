using System.Security.Cryptography;
using System.Text;

namespace RoleBasedJwt3TierMVC.Helpers
{
    public class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new Exception("Password cannot be null or empty");

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
