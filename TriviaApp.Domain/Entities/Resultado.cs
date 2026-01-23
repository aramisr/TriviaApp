using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TriviaApp.Domain.Entities
{
    public class Resultado
    {
        public int ResultadoId { get; set; }
        public int UsuarioId { get; set; }
        public int CategoriaId { get; set; }
        public string Username { get; set; }
        public string Categoria { get; set; }
        public int Puntaje { get; set; }
        public DateTime Fecha { get; set; }
    }
}
