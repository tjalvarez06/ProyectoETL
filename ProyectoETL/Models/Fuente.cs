using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoETL.Models
{
    public class Fuente
    {
        public string Nombre { get; set; }
        public string? IdFuente { get; set; }
        public DateTime? FechaCarga { get; set; }

        public Fuente(string nombre, string? idFuente, DateTime? fechaCarga)
        {
            Nombre = nombre; IdFuente = idFuente; FechaCarga = fechaCarga;
        }

    }
}
