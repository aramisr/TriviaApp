namespace TriviaApp.Web.Model
{
    public class GameResultRequestDTO
    {
        public int UsuarioId { get; set; }
        public int CategoriaId { get; set; }
        public List<int> RespuestasSeleccionadas { get; set; }
    }
}
