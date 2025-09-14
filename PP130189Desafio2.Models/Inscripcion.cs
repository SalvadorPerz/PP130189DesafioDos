using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PP130189Desafio2.Models
{
    public class Inscripcion
    {
        public int IdInscripcion { get; set; }
        public DateTime FechaInscripcion { get; set; }
        public int IdEstudiante { get; set; }
        public int IdCurso { get; set; }
    }
}
