using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Consulta.DAL.Models
{
    public class Participantes
    {
        public int idParticipante { get; set; }
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Titulo { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Company { get; set; }

    }
}
