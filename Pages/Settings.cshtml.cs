using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MY_GAME.Models;

namespace MY_GAME.Pages
{
    [IgnoreAntiforgeryToken]
    public class SettingsModel : PageModel
    {
        public List<string> Moves => GameRules.Moves;

        public IActionResult OnPostSetcount(int count)
        {
            if (count <= 0 || count % 2 == 0 || count < 3)
            {
                ModelState.AddModelError("", "You can only add an odd number of moves (min = 3).");
                return Page();
            }
            else
            {
                Moves.Clear();
                Moves.AddRange(new[] { "Rock", "Scissors", "Paper" });

                var existing = new HashSet<string>(Moves);

                for (int i = 0; i < count - 3; i++)
                {

                    var name = GameState.GenerateName(existing);
                    Moves.Add(name);
                    existing.Add(name);
                }

                GameState.ResetRound();

                return RedirectToPage();
            }

        }
        public void OnGet()
        {
            ModelState.Clear();
        }

      
        public IActionResult OnPostDelete(int id)
        {
            if (Moves.Count > 3 && id >= 0 && id < Moves.Count)
            {
                Moves.RemoveAt(id);
            }

            GameState.ResetRound();

            return RedirectToPage();
        }

        public IActionResult OnPostRename(int id, string? newName)
        {
            if (id < 0 || id >= Moves.Count)
                return RedirectToPage();

            if (string.IsNullOrEmpty(newName))
            {
                ModelState.AddModelError("", "Name cannot be empty.");
                return Page();
            }

            newName = newName?.Trim();

            bool nameExists = Moves.Where((move, index) => index != id).Any(move => move.Equals(newName, StringComparison.OrdinalIgnoreCase));

            if (nameExists)
            {
                ModelState.AddModelError("", "Name must be unique.");
                return Page();
            }
            
            if (newName.Length > 15)
            {
                ModelState.AddModelError("", "Name is too long (max 15 characters).");
                return Page();
            }

            Moves[id] = newName;
            GameState.ResetRound();

            return RedirectToPage();
        }
        public IActionResult OnPostReorder([FromBody] List<int> order)
        {
            if (order == null || order.Count != Moves.Count || order.Any(i => i < 0 || i >= Moves.Count))
                return BadRequest();

            var newList = order.Select(i => Moves[i]).ToList();

            Moves.Clear();
            Moves.AddRange(newList);

            GameState.ResetRound();

            return new OkResult();
        }


        public IActionResult OnPostReset()
        {
            Moves.Clear();
            Moves.AddRange(new[] { "Rock", "Scissors", "Paper"});
            GameState.ResetRound();

            return RedirectToPage();
        }

    }
}
