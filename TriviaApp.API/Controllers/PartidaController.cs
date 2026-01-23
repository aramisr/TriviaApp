using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using TriviaApp.API.DTOs;
using TriviaApp.Application.Interfaces.Services;

namespace TriviaApp.API.Controllers
{
    [ApiController]
    [Route("api/resultados")]
    public class PartidaController : ControllerBase
    {
        private readonly IResultadoService _resultadoService;

        public PartidaController(IResultadoService resultadoService)
        {
            _resultadoService = resultadoService;
        }

        // Guardar resultado de la partida jugada
        [HttpPost]
        public async Task<IActionResult> SaveResultadoPartida([FromBody] ResultadoRequestDTO request)
        {
            await _resultadoService.SaveResultadoAsync(
                request.UsuarioId,
                request.CategoriaId,
                request.Puntaje
            );

            return Ok();
        }

        // Historial de partida by usuario
        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> GetHistorialPartidaByUsuario(int usuarioId)
        {
            var resultados = await _resultadoService.GetHistorialAsync(usuarioId);

            return Ok(resultados.Select(r => new ResultadoResponseDTO
            {
                Username = r.Username,
                Categoria = r.Categoria,
                Puntaje = r.Puntaje,
                Fecha = r.Fecha
            }));
        }
    }
}
