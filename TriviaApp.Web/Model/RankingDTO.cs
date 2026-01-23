namespace TriviaApp.Web.Model
{
    public class RankingDTO
    {
        public string Username { get; set; }
        public int PuntajeTotal { get; set; }
        public int PartidasJugadas { get; set; }
        public DateTime UltimaPartida { get; set; }
    }
}
