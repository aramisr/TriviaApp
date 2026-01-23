using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TriviaApp.Web.Services;

namespace TriviaApp.Web.Pages.Auth
{
    public class RegisterModel : PageModel
    {
        private readonly TriviaApiService _api;

        public RegisterModel(TriviaApiService api)
        {
            _api = api;
        }

        [BindProperty]
        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Password { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var success = await _api.RegisterAsync(Username, Password);

            if (!success)
            {
                Message = "El usuario ya existe";
                return Page();
            }

            return RedirectToPage("/Auth/Login");
        }
    }
}
