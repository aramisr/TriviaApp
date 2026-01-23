namespace TriviaApp.Web.Model
{
    public class QuestionDTO
    {
        public int PreguntaId { get; set; }
        public string Texto { get; set; }
        public List<AnswerDTO> Respuestas { get; set; }
    }
}
