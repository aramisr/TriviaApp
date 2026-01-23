using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using TriviaApp.API.DTOs;
using TriviaApp.Application.Interfaces.Services;

namespace TriviaApp.API.Controllers
{
    [ApiController]
    [Route("api/partida")]
    public class PartidaController : ControllerBase
    {
        private readonly IPartidaService _resultadoService;

        public PartidaController(IPartidaService resultadoService)
        {
            _resultadoService = resultadoService;
        }

        // Guardar resultado de la partida jugada
        [HttpPost("SaveResultadoPartida")]
        public async Task<IActionResult> SaveResultadoPartida([FromBody] ResultadoRequestDTO request)
        {
            if (request.Puntaje < 0)
                return BadRequest("Puntaje inválido");

            await _resultadoService.SaveResultadoAsync(
                request.UsuarioId,
                request.CategoriaId,
                request.Puntaje
            );

            return Ok(new ResultadoResponseDTO
            {
                Puntaje = request.Puntaje
            });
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
