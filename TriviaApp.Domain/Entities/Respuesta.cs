using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TriviaApp.Domain.Entities
{
    public class Respuesta
    {
        public int RespuestaId { get; set; }
        public string Texto { get; set; }
        public bool RespuestaCorrecta { get; set; }
    }
}
