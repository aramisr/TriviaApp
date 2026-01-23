using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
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
        public string Username { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Message { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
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
