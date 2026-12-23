using Syllabore;

namespace MY_GAME.Models
{
    public static class GameState
    {
        public static int? PlayerMove { get; set; }
        public static int? ComputerMove { get; set; }
        public static string? Key { get; set; }
        public static string? Hmac { get; set; }
        public static int? Result { get; set; }

        public static void ResetRound()
        {
            PlayerMove = null;
            ComputerMove = null;
            Key = null;
            Hmac = null;
            Result = null;
        }

        private static readonly NameGenerator generator = new NameGenerator();
        public static string GenerateName(IReadOnlySet<string> existNames)
        {

            var name = generator.Next();

            while (existNames.Contains(name))
            {
                name = generator.Next();
            }

            return name;
        }
    }
}
