using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TriviaApp.Web.Model;
using TriviaApp.Web.Services;

namespace TriviaApp.Web.Pages.Ranking
{
    public class RankingModel : PageModel
    {
        private readonly TriviaApiService _api;

        public RankingModel(TriviaApiService api)
        {
            _api = api;
        }

        public List<RankingDTO> Ranking { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!HttpContext.Session.Keys.Contains("UsuarioId"))
                return RedirectToPage("/Auth/Login");

            Ranking = await _api.GetRankingAsync();
            return Page();
        }
    }
}
