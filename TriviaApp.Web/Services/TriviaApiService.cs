using System.Net.Http;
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
        // TRIVIA
        // ============================

        public async Task<List<CategoryDTO>> GetCategoriesAsync()
        {
            return await _http.GetFromJsonAsync<List<CategoryDTO>>("trivia/Categorias")
                   ?? new List<CategoryDTO>();
        }

        public async Task<List<QuestionDTO>> IniciarJuegoAsync(int categoriaId)
        {
            return await _http.GetFromJsonAsync<List<QuestionDTO>>(
                $"trivia/IniciarJuego/{categoriaId}"
            ) ?? new List<QuestionDTO>();
        }

        public async Task<int> SavePartidaAsync(GameResultRequestDTO request)
        {
            var response = await _http.PostAsJsonAsync("partida/SaveResultadoPartida", request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<GameResultResponseDTO>();

            return result?.Puntaje ?? 0;
        }

        // ============================
        // HISTORIAL PARTIDAS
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
                "Ranking/GetRanking"
            ) ?? new List<RankingDTO>();
        }
    }
}
