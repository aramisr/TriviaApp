using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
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
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Error { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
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
