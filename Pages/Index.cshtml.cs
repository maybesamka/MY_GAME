using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MY_GAME.Models;

namespace MY_GAME.Pages
{
    public class IndexModel : PageModel
    {
        public List<string> Moves => GameRules.Moves;
        public IActionResult OnPostPlay(int moveIndex)
        {
            GameState.PlayerMove = moveIndex;
            

            GameState.Result = GameRules.GetResult(GameState.PlayerMove.Value, GameState.ComputerMove.Value, Moves.Count);
            return RedirectToPage();
        }
        
        public IActionResult OnPostNewRound()
        {
            GameState.PlayerMove = null;
            GameState.ComputerMove = null;
            GameState.Result = null;
            GameState.Hmac = null;
            GameState.Key = null;

            return RedirectToPage();
        }
        public void OnGet()
        {
            if (GameState.ComputerMove == null)
            {
                GameState.ComputerMove = Random.Shared.Next(Moves.Count);
                GameState.Key = Security.MakeKey();
                GameState.Hmac = Security.CreateHmac(GameState.Key, Moves[GameState.ComputerMove.Value]);
            }
            
        }
        public IActionResult OnGetCalcHmac(string key, string move)
        {
            try
            {
                var hmac = Security.CreateHmac(key, move);
                return Content(hmac);
            }
            catch
            {
                return Content("Invalid key");
            }
        }
    }
}
