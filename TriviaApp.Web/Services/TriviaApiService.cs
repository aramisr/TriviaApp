using TriviaApp.Web.Model;

namespace TriviaApp.Web.Services
{
    public class TriviaApiService
    {
        private readonly HttpClient _http;

        public TriviaApiService(HttpClient http)
        {
            _http = http;
        }

        // ============================
        // AUTENTICACIÓN
        // ============================

        public async Task<LoginResponseDTO?> LoginAsync(string username, string password)
        {
            var response = await _http.PostAsJsonAsync("auth/Login", new
            {
                Username = username,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<LoginResponseDTO>();
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            var response = await _http.PostAsJsonAsync("auth/SaveUsuario", new
            {
                Username = username,
                Password = password
            });

            return response.IsSuccessStatusCode;
        }

        // ============================
        // CATEGORÍAS
        // ============================

        public async Task<List<CategoryDTO>> GetCategoriesAsync()
        {
            return await _http.GetFromJsonAsync<List<CategoryDTO>>("trivia/categorias")
                   ?? new List<CategoryDTO>();
        }

        // ============================
        // JUEGO
        // ============================

        public async Task<List<QuestionDTO>> GetGameAsync(int categoriaId)
        {
            return await _http.GetFromJsonAsync<List<QuestionDTO>>(
                $"trivia/jugar/{categoriaId}"
            ) ?? new List<QuestionDTO>();
        }

        public async Task<int> FinalizarJuegoAsync(GameResultRequestDTO request)
        {
            var response = await _http.PostAsJsonAsync("trivia/finalizar", request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<GameResultResponseDTO>();

            return result?.Puntaje ?? 0;
        }

        // ============================
        // HISTORIAL
        // ============================

        public async Task<List<HistoryDTO>> GetHistoryAsync(int usuarioId)
        {
            return await _http.GetFromJsonAsync<List<HistoryDTO>>(
                $"history/{usuarioId}"
            ) ?? new List<HistoryDTO>();
        }

        // ============================
        // RANKING
        // ============================

        public async Task<List<RankingDTO>> GetRankingAsync()
        {
            return await _http.GetFromJsonAsync<List<RankingDTO>>(
                "ranking"
            ) ?? new List<RankingDTO>();
        }
    }
}
