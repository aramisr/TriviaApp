using Microsoft.AspNetCore.Mvc;
using TriviaApp.API.DTOs;
using TriviaApp.Application.Interfaces.Services;

namespace TriviaApp.API.Controllers
{
    [ApiController]
    [Route("api/trivia")]
    public class TriviaController : ControllerBase
    {
        private readonly ITriviaService _triviaService;

        public TriviaController(ITriviaService triviaService)
        {
            _triviaService = triviaService;
        }

        // Categorías
        [HttpGet("categorias")]
        public async Task<IActionResult> ObtenerCategorias()
        {
            var categorias = await _triviaService.GetCategoriasAsync();
            return Ok(categorias);
        }

        // Juego
        [HttpGet("jugar/{categoriaId}")]
        public async Task<IActionResult> Jugar(int categoriaId)
        {
            var preguntas = await _triviaService.GetTriviaAsync(categoriaId);

            var response = preguntas.Select(p => new TriviaResponseDTO
            {
                PreguntaId = p.PreguntaId,
                Texto = p.Texto,
                Respuestas = p.Respuestas.Select(r => new RespuestaDTO
                {
                    RespuestaId = r.RespuestaId,
                    Texto = r.Texto
                }).ToList()
            });

            return Ok(response);
        }
    }
}