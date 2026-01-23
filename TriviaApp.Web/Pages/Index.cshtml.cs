using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TriviaApp.Web.Model;
using TriviaApp.Web.Services;

namespace TriviaApp.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly TriviaApiService _triviaApiService;

        public IndexModel(ILogger<IndexModel> logger, TriviaApiService triviaApiService)
        {
            _logger = logger;
            _triviaApiService = triviaApiService;
        }
        public List<CategoryDTO> Categorias { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            // Validar sesión
            if (!HttpContext.Session.Keys.Contains("UsuarioId"))
                return RedirectToPage("/Auth/Login");

            // Obtener categorías
            Categorias = await _triviaApiService.GetCategoriesAsync();

            Categorias = Categorias.OrderBy(x => Guid.NewGuid()).Take(2).ToList();

            return Page();
        }
    }
}
