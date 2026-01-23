namespace TriviaApp.API.DTOs
{
    public class ResultadoResponseDTO
    {
        public string Username { get; set; }
        public string Categoria { get; set; }
        public int Puntaje { get; set; }
        
        public DateTime Fecha { get; set; }
    }
}
