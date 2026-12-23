using System.Collections.Generic;

namespace MY_GAME.Models
{
    public static class GameRules
    {

        public static int GetResult(int playerIndex, int computerIndex, int totalMoves)
        {
            if (playerIndex == computerIndex) return 0;

            int distance = (computerIndex - playerIndex + totalMoves) % totalMoves;
             
            return distance <= totalMoves /2 ? 1 : -1;
        }
        public static List<string> Moves { get; } = new List<string>
        {
            "Rock", "Scissors", "Paper",
        };

    }
}
