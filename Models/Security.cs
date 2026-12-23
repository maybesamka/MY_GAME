using System.Security.Cryptography;
using System.Text;

namespace MY_GAME.Models
{
    public static class Security
    {
        public static string MakeKey()
        {

            var bytes = RandomNumberGenerator.GetBytes(32);

            return Convert.ToHexString(bytes);
        }

        public static string CreateHmac(string hexKey, string move)
        {
            var key = Convert.FromHexString(hexKey);

            return Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(move)));

        }
    }
}
