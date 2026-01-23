using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TriviaApp.Domain.Entities
{
    public class Pregunta
    {
        public int PreguntaId { get; set; }
        public string Texto { get; set; }
        public List<Respuesta> Respuestas { get; set; } = new();
    }
}
