using System;
using System.Security.Cryptography;
using System.Text;

namespace RestaurantAuth.Services
{
    public static class HashService
    {
        public static string HashPassword(string password)
        {
            byte[] sourceBytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = SHA256.HashData(sourceBytes);
            return Convert.ToHexString(hash);
        }
    }
}
