using System.Security.Cryptography;
using System.Text;

namespace MenedzerZadan.Services;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] hashBytes = SHA256.HashData(passwordBytes);

        return Convert.ToHexString(hashBytes);
    }
}
