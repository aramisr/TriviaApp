namespace TriviaApp.API.DTOs
{
    public class TriviaResponseDTO
    {
        public int PreguntaId { get; set; }
        public string Texto { get; set; }
        public List<RespuestaDTO> Respuestas { get; set; }
    }
}
