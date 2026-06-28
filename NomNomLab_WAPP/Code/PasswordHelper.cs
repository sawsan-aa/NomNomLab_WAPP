using System;
using System.Security.Cryptography;
using System.Text;

namespace NomNomLab_WAPP
{
    // We never store the real password. We store a hash of (salt:password).
    // The salt is a random little string saved next to the user so two people
    // with the same password don't get the same hash.
    public static class PasswordHelper
    {
        public static string MakeSalt()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 6);
        }

        public static string Hash(string password, string salt)
        {
            SHA256 sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(salt + ":" + password);
            byte[] hash = sha.ComputeHash(bytes);

            StringBuilder sb = new StringBuilder();
            foreach (byte b in hash)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }
}
