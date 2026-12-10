using System;
using System.Text;

namespace RestaurantAuth.Services
{
    public static class CaptchaGenerator
    {
        private static readonly Random _random = new();
        private const string Characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public static string GenerateCaptchaText(int length = 6)
        {
            StringBuilder sb = new(length);
            for (int i = 0; i < length; i++)
                sb.Append(Characters[_random.Next(Characters.Length)]);
            return sb.ToString();
        }
    }
}
