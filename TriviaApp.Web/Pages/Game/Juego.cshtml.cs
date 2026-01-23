using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TriviaApp.Web.Model;
using TriviaApp.Web.Services;

namespace TriviaApp.Web.Pages.Game
{
    public class JuegoModel : PageModel
    {
        private readonly TriviaApiService _triviaApiService;

        public JuegoModel(TriviaApiService triviaApiService)
        {
            _triviaApiService = triviaApiService;
        }

        public List<QuestionDTO> Preguntas { get; set; } = new();

        [BindProperty]
        public List<int> RespuestasSeleccionadas { get; set; } = new();

        public int PuntajeFinal { get; set; }

        public async Task<IActionResult> OnGetAsync(int categoriaId)
        {
            if (!HttpContext.Session.Keys.Contains("UsuarioId"))
                return RedirectToPage("/Auth/Login");

            Preguntas = await _triviaApiService.IniciarJuegoAsync(categoriaId);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int categoriaId)
        {
            Preguntas = await _triviaApiService.IniciarJuegoAsync(categoriaId);

            int puntaje = 0;

            for (int i = 0; i < Preguntas.Count; i++)
            {
                var respuestaCorrecta = Preguntas[i]
                    .Respuestas
                    .First(r => r.RespuestaCorrecta);

                if (RespuestasSeleccionadas[i] == respuestaCorrecta.RespuestaId)
                    puntaje++;
            }

            PuntajeFinal = puntaje;

            // Guardar resultado partida
            await _triviaApiService.SavePartidaAsync(new GameResultRequestDTO
            {
                UsuarioId = HttpContext.Session.GetInt32("UsuarioId")!.Value,
                CategoriaId = categoriaId,
                Puntaje = puntaje
            });

            return RedirectToPage("Game/ResultadoPartida", new { puntaje });
        }
    }
}
