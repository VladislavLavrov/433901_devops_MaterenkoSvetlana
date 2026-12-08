using System.Security.Cryptography;
using System.Text;

namespace CrmMetal.Services;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public static bool Verify(string password, string storedHash) =>
        string.Equals(Hash(password), storedHash, StringComparison.OrdinalIgnoreCase);
}
