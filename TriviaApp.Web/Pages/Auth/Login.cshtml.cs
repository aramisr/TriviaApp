using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TriviaApp.Web.Services;

namespace TriviaApp.Web.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly TriviaApiService _api;

        public LoginModel(TriviaApiService api)
        {
            _api = api;
        }

        [BindProperty]
        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Password { get; set; } = string.Empty;

        public string Error { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _api.LoginAsync(Username, Password);

            if (user == null)
            {
                Error = "Usuario o contraseña incorrectos";
                return Page();
            }

            HttpContext.Session.SetInt32("UsuarioId", user.UsuarioId);
            HttpContext.Session.SetString("Username", user.Username);

            return RedirectToPage("/Index");
        }
    }
}
