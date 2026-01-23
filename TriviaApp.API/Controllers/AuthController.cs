using Microsoft.AspNetCore.Mvc;
using TriviaApp.API.DTOs;
using TriviaApp.Application.Interfaces.Services;

namespace TriviaApp.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public AuthController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("SaveUsuario")]
        public async Task<IActionResult> SaveUsuario([FromBody] AuthRequestDTO request)
        {
            try
            {
                await _usuarioService.SaveUsuarioAsync(
                    request.Username,
                    request.Password
                );

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] AuthRequestDTO request)
        {
            var usuario = await _usuarioService.LoginAsync(
                request.Username,
                request.Password
            );

            if (usuario == null)
                return Unauthorized("Las credenciales son inválidas");

            return Ok(new AuthResponseDTO
            {
                UsuarioId = usuario.UsuarioId,
                Username = usuario.Username
            });
        }
    }
}
