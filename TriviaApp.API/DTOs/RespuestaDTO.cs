namespace TriviaApp.API.DTOs
{
    public class RespuestaDTO
    {
        public int RespuestaId { get; set; }
        public string Texto { get; set; }
        public bool RespuestaCorrecta { get; set; }
    }
}
