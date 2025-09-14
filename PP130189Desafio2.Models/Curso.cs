using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PP130189Desafio2.Models
{
    public class Curso
    {
        public int IdCurso { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Nivel { get; set; }
        public int IdInstructor { get; set; }
    }
}
