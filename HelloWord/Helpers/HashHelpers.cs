using System.Security.Cryptography;
using System.Text;

namespace HelloWorld.Helpers
{
    public static class HashHelpers
    {
        public static string Md5Hex(string input)
        {
            using var md5 = MD5.Create();
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
            return string.Concat(bytes.Select(b => b.ToString("x2")));
        }

        public static string ToBase64(string input)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
        }
    }
}
