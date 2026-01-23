using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TriviaApp.Domain.Entities
{
    public class Ranking
    {
        public int UsuarioId { get; set; }
        public string Username { get; set; }
        public int PuntajeTotal { get; set; }
    }
}
