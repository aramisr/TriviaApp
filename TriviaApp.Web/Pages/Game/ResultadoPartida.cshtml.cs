using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TriviaApp.Web.Pages.Game
{
    public class ResultadoPartidaModel : PageModel
    {
        public int Puntaje { get; set; }

        public void OnGet(int puntaje)
        {
            Puntaje = puntaje;
        }
    }
}
